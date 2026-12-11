using System;

namespace SkyCD.Plugin.Metadata.Text.Exceptions;

public sealed class TextInvalidEncodingException(string encodingName, Exception innerException)
    : TextDecodeException($"the payload is not valid {encodingName}", innerException);
