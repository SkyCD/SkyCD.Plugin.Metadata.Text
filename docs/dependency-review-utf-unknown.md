# Dependency review: UTF.Unknown 2.8.0

Review for issue #30, the encoding detector used by `SkyCD.Plugin.Metadata.Text`.

## Functional fit

UTF.Unknown is a maintained C# charset detector based on Ude and uchardet (ports of the Mozilla
Universal Charset Detector). It identifies candidate encodings from raw bytes without decoding or
validating input, which fits the plugin's conservative policy: a BOM stays authoritative, strict
UTF-8 validation decides UTF-8, and the detector is consulted only for sources that fail strict
UTF-8 validation. Only candidates that refine the documented ISO-8859-1 fallback are accepted, and
the plugin maps them to fixed schema names (`iso-8859-1`, `windows-1252`) so detector changes
cannot rename a stored value. Detection reads at most the leading 64 KB of the scan window.

## Maintenance

- Package: `UTF.Unknown` 2.8.0 (latest stable, published 2026).
- Project: https://github.com/CharsetDetector/UTF-unknown
- License: MPL-1.1 (NuGet license expression).
- Target framework used here: `net10.0`, which has no package dependencies. The `netstandard2.0`
  dependency group is not restored by this project.

## License policy

The host dependency policy (`docs/legal/dependency-policy.md` in the SkyCD host repository) lists
MPL-1.0/1.1/2.0 as Reciprocal with MEDIUM severity, approved at the `CRITICAL,HIGH` Trivy gate.
No policy change or exception is required. The package is used unmodified; its source is available
from the project repository above.

## Alternatives considered

Continuing with the hand-written detector keeps zero dependencies, but it cannot distinguish
Windows-1252 punctuation from ISO-8859-1 C1 controls, so those files are rejected as binary. Ude
and Ude.NetStandard are the older packages behind UTF.Unknown; UTF.Unknown supersedes them with an
updated API and the same license family.
