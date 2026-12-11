namespace SkyCD.Plugin.Metadata.Text.Exceptions;

public sealed class TextInvalidLengthException()
    : TextDecodeException("the source reports a negative length");
