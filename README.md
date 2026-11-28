# Plain Text Previews and Searchable Excerpts for SkyCD

Read a bounded, searchable excerpt, identify its encoding, and generate a thumbnail.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **Plain Text Previews and Searchable Excerpts**, and install the plugin. Restart SkyCD to load it.

## Supported formats

[Plain text](https://www.loc.gov/preservation/digital/formats/fdd/fdd000053.shtml), [Markdown](https://commonmark.org/), [CSV](https://www.rfc-editor.org/rfc/rfc4180), and common plain-text source files.

## Run the tests

Use the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source.

    dotnet test tests/SkyCD.Plugin.Metadata.Text.Tests/SkyCD.Plugin.Metadata.Text.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) accompanies the extracted code.
