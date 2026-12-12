# File Gallery Control for K2 SmartForms

A custom SmartForms control that displays files from a SmartObject. It renders a horizontally scrollable gallery with file-type icons and provides preview and download handlers.

## Build locally

1. Install Visual Studio with the .NET Framework 4.8 developer pack.
2. Copy the K2 SmartForms SDK assemblies listed in the project file from your licensed installation into `Controls.FileGallery/RequiredDlls/`. Add the Newtonsoft.Json 12 assembly with the version expected by the project.
3. Build `Controls.FileGallery.sln` in Release mode with MSBuild.
4. Register the compiled control through your K2 installation's supported procedure. Use a development environment to test the SmartObject mapping, preview and download paths.

The repository contains the control source. The SDK binaries and internal project and deployment materials are distributed separately through their respective owners. Use the SDK under your K2 licence.
