using System;

namespace SkyCD.Plugin.Metadata.Text.Exceptions;

/// <summary>
/// Exception thrown when a source on the text allow-list cannot be decoded as text.
/// </summary>
public abstract class TextDecodeException : Exception
{
    private const string PredefinedMessage = "The text source could not be read.";

    protected TextDecodeException()
        : base(PredefinedMessage)
    {
    }

    protected TextDecodeException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected TextDecodeException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
