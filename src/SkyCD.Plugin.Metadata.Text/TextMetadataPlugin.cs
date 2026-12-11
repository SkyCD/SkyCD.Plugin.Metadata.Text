using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Text.Models;
using SkyCD.Plugin.Metadata.Text.Parsing;

namespace SkyCD.Plugin.Metadata.Text;

/// <summary>
/// Extracts typed facts and a bounded plain-text excerpt from a text source. The original is never modified.
/// </summary>
/// <remarks>
/// The excerpt is stored as inert text: markup is never interpreted, no HTML or script is parsed or run, and
/// embedded links are never followed. That is structural rather than a policy promise — the plugin holds
/// bytes from a bounded source and no path, so there is nothing to resolve a reference against.
/// </remarks>
public sealed class TextMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Text Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private readonly TextPluginOptions options;

    public TextMetadataPlugin()
        : this(TextPluginOptions.Default)
    {
    }

    public TextMetadataPlugin(TextPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public string OutputSchemaId => TextSchema.MetadataSchemaId;
    public int OutputSchemaVersion => TextSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => TextSchema.MetadataPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => TextSchema.MetadataUnits;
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

        input.Progress?.Report(new MediaProgress(0.6));

        var analysis = TextAnalyzer.Analyze(window.Bytes, window.ScanComplete, extension, options);

        properties[TextSchema.Encoding] = analysis.EncodingName;
        properties[TextSchema.HasByteOrderMark] = analysis.HasByteOrderMark;
        properties[TextSchema.LineEndings] = analysis.LineEndings;
        properties[TextSchema.LineCount] = analysis.LineCount;
        properties[TextSchema.CharacterCount] = analysis.CharacterCount;
        if (window.SourceLength is { } sourceLength)
            properties[TextSchema.ByteLength] = sourceLength;
        properties[TextSchema.TextKind] = TextAnalyzer.Classify(extension);
        properties[TextSchema.ScanComplete] = analysis.ScanComplete;
        properties[TextSchema.ExcerptTruncated] = analysis.ExcerptTruncated;

        if (analysis.Excerpt.Length > 0)
        {
            properties[TextSchema.TextExcerpt] = analysis.Excerpt;
        }

        if (!string.IsNullOrWhiteSpace(analysis.Title))
        {
            properties[TextSchema.Title] = analysis.Title;
        }

        input.Progress?.Report(new MediaProgress(1));
        return MetadataGatheringResult.Success(SourceId);
    }
}
