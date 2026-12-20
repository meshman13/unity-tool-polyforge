# PolyForge

PolyForge is a Unity Editor tool that combines multiple meshes into a single mesh to reduce draw calls and improve performance. It also lets you fix normals, adjust pivots, manage colliders, and export FBX files directly inside Unity.

The tool window is organized into four sections: **Options**, **Configuration**, **Modifiers**, and **Source**.

<p align="center">
  <img src="Preview/Dark.png" width="256">
  <img src="Preview/Light.png" width="256">
</p>

## Table of Contents

- [Installation](#installation)
- [Usage](#usage)
- [Options](#options)
- [Configuration](#configuration)
- [Modifiers](#modifiers)
- [Source](#source)
- [Requirements](#requirements)
- [Single Object Mode](#single-object-mode)

---

## Installation

### Git URL

1. Copy the Git URL of this repository.
2. In Unity, open **Window > Package Manager**.
3. Click **+** and select **Add package from git URL...**.
4. Paste the URL and click **Install**.

### .unitypackage

1. Open the **Releases** section of this repository.
2. Download the latest `.unitypackage` file.
3. In Unity, go to **Assets > Import Package > Custom Package**.
4. Select the file and click **Import**.

---

## Usage

1. Open the tool from **Tools > OrbitWorks STUDIOS > PolyForge**.
2. Drag and drop the GameObjects you want to combine into the **Source** section.
3. Adjust the settings in **Options**, **Configuration**, and **Modifiers**.
4. Click **Forge**.

---

## Options

| Setting | Description |
| --- | --- |
| Disable Originals | Disables all original source objects after the meshes are combined. |
| Generate Prefab | Creates a prefab from the combined mesh. A **Prefab Location** field appears for choosing the save folder. |
| Generate FBX | Exports the combined mesh as an FBX file. An **FBX Location** field appears for choosing the save folder. Requires the FBX Exporter package. |
| Embed Textures | Embeds the textures used by the materials in the exported FBX file. |
| FBX Format | Export format of the FBX file: Binary or ASCII. |
| Vertex Limit | Index format of the combined mesh. 16-bit supports up to 65,535 vertices. 32-bit supports more than 65,535 vertices. |

---

## Configuration

| Setting | Description |
| --- | --- |
| Name | Name of the combined mesh. |
| Mesh Location | Folder where the combined mesh asset is saved. |
| Material Type | **Single** assigns one material to the combined mesh and shows a material field. **Separate** merges meshes that share a material and keeps different materials separate, so the combined mesh can have multiple materials. |
| Collider Type | **Mesh Collider** creates one mesh collider for the combined mesh. **Copy Collider** copies the colliders of the source objects (box, sphere, mesh, and so on) and makes them children of the combined mesh. |
| Pivot Position | **Default** centers the pivot on the combined mesh. **World Origin** sets it to 0,0,0 in world space. **GameObject** uses an assigned GameObject as the pivot. **Source Object** lets you pick a pivot from the source meshes in the Source section. |

---

## Modifiers

| Setting | Description |
| --- | --- |
| Flip Normals | Flips the normals of the selected source meshes. Useful for meshes that appear inside-out. |
| Recalculate Normals | Rebuilds the normals for correct lighting and shading. |
| Recalculate Tangents | Recalculates tangents, which are required for proper normal map rendering. |
| Generate Lightmap UVs | Creates secondary UVs so the mesh works with Unity's lightmapping system. |

---

## Source

Drag and drop GameObjects into this section. Each entry represents a source mesh that is included in the combined mesh.

| Button | Description |
| --- | --- |
| Remove (✕) | Removes the mesh from the combine list. |
| Pivot (●) | Sets the pivot of the combined mesh to this source object. Only visible when Pivot Position is set to Source Object. |
| Flip Normals (~) | Chooses which meshes have their normals flipped. Only visible when Flip Normals is enabled. |
| Clear All | Removes all meshes from the source list. |

---

## Requirements

- **Unity:** Unity 6 or newer
- **Render pipelines:** Built-in, Universal (URP), High Definition (HDRP)
- **FBX Exporter package:** Only required for **Generate FBX**. Install it from the Package Manager.

---

## Single Object Mode

You do not need to combine multiple objects to use the other features. Add a single GameObject, or only the ones you need, to:

- Change the pivot position
- Flip normals
- Recalculate normals
- Recalculate tangents
- Generate an FBX file