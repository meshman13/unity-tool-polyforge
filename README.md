# PolyForge

**PolyForge** is a Unity Editor tool designed for game developers that allows you to combine multiple meshes into a single optimized mesh, helping reduce draw calls and improve performance in your scenes. It also provides options to handle common mesh tasks directly inside Unity, including fixing normals, adjusting pivots, managing colliders, and generating FBX files.

<p align="center">
  <img src="Preview/Light.png" width="256">
  <img src="Preview/Dark.png" width="256">
</p>

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Usage](#usage)
- [Requirements](#requirements)
- [Bonus](#bonus)

## Features

| Feature                  | Description                                                                                                                                                                                                                                       |
| ------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --- |
| **Disable Originals**    | If enabled, disables the original source objects after combining.                                                                                                                                                                                 |
| **Generate Prefab**      | If enabled, creates a prefab of the combined mesh.                                                                                                                                                                                                |
| **Generate FBX**         | If enabled, creates an FBX of the combined mesh. <br>• **Embed Textures**: If enabled, embeds textures inside the generated FBX file. <br>• **FBX Format**: Choose the export format for the FBX file between **ASCII** or **Binary**.            |     |
| **Vertex Limit**         | Choose between 16-bit or 32-bit vertex formats.                                                                                                                                                                                                   |
| **Name**                 | Sets the name of the combined mesh.                                                                                                                                                                                                               |
| **Mesh Location**        | Specifies where the combined mesh asset will be saved.                                                                                                                                                                                            |
| **Material Type**        | Choose between **Single** or **Separate** materials for the combined mesh: <br>• **Single**: Uses a single material <br>• **Separate**: Preserves original materials for each submesh.                                                            |
| **Collider Type**        | Choose how colliders are handled: <br>• **Mesh Collider**: Creates a collider for the combined mesh <br>• **Copy Colliders**: Copies colliders from source objects under the combined mesh.                                                       |
| **Pivot Position**       | Sets the pivot of the combined mesh: <br>• **Default**: Center of combined mesh <br>• **World Origin**: Sets the pivot to (0,0,0)<br>• **GameObject**: Uses a reference object <br>• **Source Object**: Uses the pivot of a selected source mesh. |
| **Flip Normals**         | Flips the normals of selected source meshes.                                                                                                                                                                                                      |
| **Recalculate Normals**  | Recalculates normals for the combined mesh.                                                                                                                                                                                                       |
| **Recalculate Tangents** | Recalculates tangents for the combined mesh.                                                                                                                                                                                                      |
| **Generate Lightmaps**   | Generates lightmap UVs for the combined mesh.                                                                                                                                                                                                     |

## Installation

### Installation via Git URL

1. Copy the Git URL of the repository.
2. Open your Unity project and go to **Package Manager**.
3. Click the **+** button and select **“Add package from Git URL…”**.
4. Paste the Git URL and click **Install**.

### Installation via .unitypackage

1. Go to the repository **Releases** section.
2. Download the latest `.unitypackage` file.
3. Open your Unity project.
4. Go to **Assets > Import Package > Custom Package**.
5. Select the package and click **Import**.

## Usage

1. In the Menu Bar, go to **OrbitWorks STUDIOS** then select **PolyForge**.
2. Drag and drop your Gameobjects.
3. Configure the settings.
4. Click **Forge**.

## Requirements

- **Supported Unity Versions:** 2018.1 and newer
- **Required Packages:** Unity FBX Exporter (only required if using the **Generate FBX** feature)
- **Render Pipeline Compatibility:** Built-in Render Pipeline, Universal Render Pipeline (URP), High Definition Render Pipeline (HDRP)

## Bonus

- You don’t always need to combine multiple GameObjects to use other features.
- Instead of dragging multiple objects, you can drag and drop a **single GameObject** (or only the ones you want) to:
  - Modify pivot position
  - Flip normals
  - Recalculate normals
  - Recalculate tangents
  - Generate FBX
