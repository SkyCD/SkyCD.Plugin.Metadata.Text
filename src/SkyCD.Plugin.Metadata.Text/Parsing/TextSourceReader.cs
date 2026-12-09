using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Text.Exceptions;
using SkyCD.Plugin.Metadata.Text.Models;

namespace SkyCD.Plugin.Metadata.Text.Parsing;

/// <summary>The leading window read from a source, and whether it was the whole file.</summary>
internal sealed record TextWindow(byte[] Bytes, bool ScanComplete, long? SourceLength);

/// <summary>
/// Reads a bounded leading window of a source.
/// </summary>
/// <remarks>
/// A text excerpt needs the beginning of a file, not all of it, so the scan window is independent of the
/// source size: a multi-gigabyte log costs one window read, and <see cref="TextWindow.ScanComplete"/> records
/// that the rest was never decoded. Only <see cref="TextSchema.ByteLength"/> reflects the whole file.
/// </remarks>
internal static class TextSourceReader
{
    private const int ChunkBytes = 64 * 1024;

    public static async Task<TextWindow> ReadWindowAsync(
        MetadataGatheringInput input,
        IDictionary<string, object> properties,
        TextPluginOptions options,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = input.Stream;
        var length = source.CanSeek ? source.Length :
            properties.TryGetValue("Length", out var value) && value is long knownLength ? knownLength : (long?)null;
        if (length < 0)
        {
            throw new TextDecodeException("the source reports a negative length");
        }

        if (length == 0)
        {
            // An empty file is a legitimate empty text document, not a failure; the analyzer reports zero
            // lines and zero characters, and the gatherer produces no preview.
            return new TextWindow([], ScanComplete: true, SourceLength: 0);
        }

        if (length > options.MaxSourceBytes)
        {
            throw new TextSourceTooLargeException(length.Value, options.MaxSourceBytes);
        }

        var windowLength = (int)Math.Min(length ?? options.MaxSourceBytes, options.MaxScanBytes);
        var buffer = new byte[windowLength];
        var offset = 0;

        while (offset < windowLength)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var count = Math.Min(ChunkBytes, windowLength - offset);
            var read = await source.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                if (length.HasValue)
                    throw new TextDecodeException($"the source ended at {offset} of {length} bytes");

                return new TextWindow(buffer[..offset], ScanComplete: true, SourceLength: offset);
            }

            offset += read;
        }

        return new TextWindow(buffer, windowLength == length, length);
    }
}
