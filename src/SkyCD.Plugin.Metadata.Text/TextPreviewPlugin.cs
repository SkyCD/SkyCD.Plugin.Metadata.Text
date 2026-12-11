using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Text.Export;
using SkyCD.Plugin.Metadata.Text.Models;
using SkyCD.Plugin.Metadata.Text.Parsing;

namespace SkyCD.Plugin.Metadata.Text;

/// <summary>Publishes a PNG of the bounded excerpt, with a plain UTF-8 fallback.</summary>
public sealed class TextPreviewPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Text Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    /// <summary>
    /// Declared as the artifact's content type. A charset parameter is intentionally omitted: the payload is
    /// always UTF-8, and stating it once here keeps consumers from guessing per source encoding.
    /// </summary>
    internal const string PreviewContentType = "text/plain";

    internal const string ThumbnailContentType = "image/png";

    private readonly TextPluginOptions options;
    private readonly ITextThumbnailRenderer renderer;

    public TextPreviewPlugin()
        : this(TextPluginOptions.Default, new SkiaTextThumbnailRenderer())
    {
    }

    public TextPreviewPlugin(TextPluginOptions options)
        : this(options, new SkiaTextThumbnailRenderer())
    {
    }

    /// <summary>Hosts and tests may supply their own renderer.</summary>
    public TextPreviewPlugin(TextPluginOptions options, ITextThumbnailRenderer renderer)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    public string OutputSchemaId => TextSchema.PreviewSchemaId;
    public int OutputSchemaVersion => TextSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => TextSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => TextSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => TextSchema.ContentTypes;
    public int GatheringPriority => 0;
    public bool IsOptIn => false;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);

        var extension = System.IO.Path.GetExtension(input.FileName) ?? string.Empty;
        var window = await TextSourceReader.ReadWindowAsync(input, properties, options, cancellationToken)
            .ConfigureAwait(false);

        input.Progress?.Report(new MediaProgress(0.4));

        var analysis = TextAnalyzer.Analyze(window.Bytes, window.ScanComplete, extension, options);

        if (analysis.Excerpt.Length == 0)
        {
            // An empty file has no preview to show; the absence is the honest empty state.
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        var png = renderer.IsAvailable
            ? await renderer.RenderAsync(analysis.Excerpt, options.MaxThumbnailDimension, cancellationToken)
                .ConfigureAwait(false)
            : null;

        input.Progress?.Report(new MediaProgress(1));

        if (png is { Length: > 0 })
        {
            properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(ThumbnailContentType, png);
        }
        else
        {
            properties[TextSchema.TextExcerpt] = new MediaPreviewArtifact(PreviewContentType, Encoding.UTF8.GetBytes(analysis.Excerpt));
        }

        return MetadataGatheringResult.Success(SourceId);
    }
}
