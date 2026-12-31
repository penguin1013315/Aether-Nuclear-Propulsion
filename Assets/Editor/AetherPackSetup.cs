#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using ModLoader;

public static class AetherPackSetup
{
    private const string Root = "Assets/Aether";
    private const string BundleName = "aether_nuclear_propulsion";

    [MenuItem("Aether/Prepare Pack Metadata")]
    public static void Prepare()
    {
        if (!AssetDatabase.IsValidFolder(Root))
        {
            Debug.LogError("Missing Assets/Aether folder. Import the Aether folder first.");
            return;
        }

        // Mark original artwork for the same bundle label used by the SFS Pack Builder.
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Textures" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter importer = AssetImporter.GetAtPath(path);
            if (importer != null)
            {
                importer.assetBundleName = BundleName;
                importer.SaveAndReimport();
            }
        }

        string packPath = Root + "/AetherPackData.asset";
        PackData data = AssetDatabase.LoadAssetAtPath<PackData>(packPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<PackData>();
            AssetDatabase.CreateAsset(data, packPath);
        }

        data.DisplayName = "Aether Nuclear & Advanced Propulsion";
        data.Version = "1.0.0";
        data.Description = "Original Aether propulsion concept pack. Includes original artwork and metadata; game-ready part prefabs still need to be authored and validated.";
        data.Author = "Aether Project";
        data.ShowIcon = false;
        EditorUtility.SetDirty(data);

        AssetImporter packImporter = AssetImporter.GetAtPath(packPath);
        packImporter.assetBundleName = BundleName;
        packImporter.SaveAndReimport();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Aether metadata prepared. In SFS > Build Pack, select bundle '" + BundleName + "'.");
    }
}
#endif
