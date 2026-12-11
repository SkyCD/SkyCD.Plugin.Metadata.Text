namespace SkyCD.Plugin.Metadata.Text.Exceptions;

public sealed class TextTruncatedSourceException(long offset, long length)
    : TextDecodeException($"the source ended at {offset} of {length} bytes");
