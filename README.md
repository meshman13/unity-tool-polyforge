# PolyForge

**PolyForge** is a Unity Editor tool designed for game developers. It allows you to combine multiple meshes into a single mesh, reducing draw calls and improving performance in your scenes.

<p align="center">
  <img src="Preview/0.png" width="512">
</p>

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Usage](#usage)
- [Requirements](#requirements)

## Features

| Feature                  | Description                                                                                                                                                                                                                                                          |
| ------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Disable Originals**    | If enabled, disables the original source objects after combining.                                                                                                                                                                                                    |
| **Generate Prefab**      | If enabled, creates a prefab of the combined mesh.                                                                                                                                                                                                                   |
| **Generate FBX**         | If enabled, creates a FBX of the combined mesh.                                                                                                                                                                                                                      |
| **Vertex Limit**         | Choose between 16-bit or 32-bit vertex formats for smaller or larger meshes.                                                                                                                                                                                         |
| **Name**                 | Sets the name of the combined mesh.                                                                                                                                                                                                                                  |
| **Mesh Location**        | Specifies where the combined mesh asset will be saved.                                                                                                                                                                                                               |
| **Material Type**        | Choose between **Single** or **Separate** materials for the combined mesh: <br>• **Single**: Uses a single material <br>• **Separate**: Preserves original materials for each submesh.                                                                               |
| **Collider Type**        | Choose how colliders are handled: <br>• **Mesh Collider**: Creates a collider for the combined mesh <br>• **Copy Colliders**: Copies colliders from source objects under the combined mesh.                                                                          |
| **Pivot Position**       | Sets the pivot of the combined mesh: <br>• **Default**: Center of combined mesh <br>• **World Origin**: Sets the pivot to the world position (0,0,0)<br>• **GameObject**: Uses a reference object <br>• **Source Object**: Uses the pivot of a selected source mesh. |
| **Flip Normals**         | Flips the normals of selected source meshes.                                                                                                                                                                                                                         |
| **Recalculate Normals**  | Recalculates normals for the combined mesh.                                                                                                                                                                                                                          |
| **Recalculate Tangents** | Recalculates tangents for the combined mesh.                                                                                                                                                                                                                         |
| **Generate Lightmaps**   | Option to generate lightmap UVs for the combined mesh.                                                                                                                                                                                                               |

## Installation

1. Copy the Git URL of the repository.
2. Open your Unity project and go to **Package Manager**.
3. Click the **+** button and select **“Add package from Git URL…”**.
4. Paste the Git URL and click **Install**.

## Usage

1. In the Menu Bar, go to OrbitWorks STUDIOS → PolyForge.
2. Drag and drop your Gameobjects.
3. Configure the settings.
4. Click Combine.

## Requirements

- **Supported Unity versions:**
  - 2018.1 and newer
- **Render pipeline compatibility:**
  - Built-in
  - URP
  - HDRP
- **Required Packages:**
  - FBX Exporter (mandatory if using the "Generate FBX" feature)
