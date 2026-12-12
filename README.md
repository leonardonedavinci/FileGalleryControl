# File Gallery Control for K2 SmartForms

A custom SmartForms control that displays files from a SmartObject. It renders a horizontally scrollable gallery with file-type icons and provides preview and download handlers.

![File Gallery showing a PDF, a spreadsheet, a document and an image](docs/file-gallery-preview.png)

*Browser preview using the control's styles and icons with sample files.*

## Compatibility

| Component | Requirement |
|---|---|
| SmartForms | A K2 SmartForms installation with the Custom Controls SDK and `controlutil.exe`. Build against the SDK assemblies from the target installation. |
| Build tools | Visual Studio or MSBuild with the .NET Framework 4.8 Developer Pack |
| JSON dependency | Newtonsoft.Json 12, as referenced in the project file |

The Release build was verified against SDK assemblies with file versions in the `5.1014` and `5.1015` ranges. That build produced warnings about Newtonsoft.Json 12/13 and the x64 Host Client API. Verify the dependencies and file flows in a development environment for your K2 release. See the [Nintex Custom Controls reference](https://help.nintex.com/en-us/k2five/devref/current/Content/Controls/Cust-Controls.html) for version-specific setup.

## Build locally

1. Install Visual Studio with the .NET Framework 4.8 developer pack.
2. Copy the K2 SmartForms SDK assemblies listed in the project file from your licensed installation into `Controls.FileGallery/RequiredDlls/`. Add the Newtonsoft.Json 12 assembly with the version expected by the project.
3. Build the solution from a Developer Command Prompt.

   ```bat
   msbuild Controls.FileGallery.sln /p:Configuration=Release
   ```

## Register and configure

1. In a development K2 environment, deploy `Controls.FileGallery/bin/Release/Controls.FileGallery.dll` following the [Nintex deployment instructions](https://help.nintex.com/en-us/nintexautomation/DevRef/current/Content/Controls/Use-ctrlutil.exe.html) for your version and topology.
2. From an elevated command prompt, register the assembly using your installation's `controlutil.exe` and the path to the deployed DLL.

   ```bat
   controlutil.exe register -assembly:"C:\path\to\Controls.FileGallery.dll"
   ```

3. In K2 Designer, add **File Gallery** to a View. Set the SmartObject and its list method as the data source. Map **Value** to the file ID and **Display** to the display name. Set **File name smart object property** to the property that supplies the file name used to select the icon.
4. Run the View with sample files. Check that the mapped files appear and test the preview and download rules you configured.

The repository contains the control source. The SDK binaries and internal project and deployment materials are distributed separately through their respective owners. Use the SDK under your K2 licence.
