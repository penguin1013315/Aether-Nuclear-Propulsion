# Aether SFS Unity Import Kit

## What this is
An import-ready Unity folder for the SFS Modding Toolkit. It contains 12 original 512×512 transparent PNG concept sprites, a JSON parts manifest, and an Editor helper that creates the toolkit `PackData` asset and labels the Aether artwork with the bundle name `aether_nuclear_propulsion`.

## Import
1. Unzip this kit.
2. Copy the `Assets/Aether` folder into the toolkit project's `Modding Toolkit/Assets/` folder.
3. Copy `Assets/Editor/AetherPackSetup.cs` into the toolkit project's `Modding Toolkit/Assets/Editor/` folder.
4. Open the project in the exact Unity version listed by the toolkit's `ProjectSettings/ProjectVersion.txt`.
5. After scripts compile, choose `Aether > Prepare Pack Metadata`.
6. Open `SFS > Build Pack`, select `aether_nuclear_propulsion`, set output filename to `Aether_Nuclear_Propulsion`, and use the created Aether PackData asset.

## Critical limitation
This kit is **not a finished game mod and does not produce a working `.pack` by itself**. The artwork is concept sprite art, not SFS-compatible part prefabs. The toolkit's builder only bundles assets that have been authored in the Unity project. Each part still needs a valid SFS `Part` prefab with correct orientation, variables, model/collider setup, and module wiring (for engines, a valid `EngineModule` and `FlowModule`, etc.). Those prefabs must be created and tested in SFS before a reliable installable pack can be claimed.

No parts, meshes, or textures were copied from the two reference `.pack` files. Only their outer format was inspected previously.
