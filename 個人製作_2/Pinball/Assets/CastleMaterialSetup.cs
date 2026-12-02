#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// 使い方: Projectウィンドウで castle_tower.obj を選択 → 右クリック → Castle > Setup URP Materials
public static class CastleMaterialSetup
{
    static readonly (string name, Color color, bool emissive)[] Defs =
    {
        ("Mat_wall",   new Color(0.93f, 0.88f, 0.74f), false),
        ("Mat_roof",   new Color(0.30f, 0.33f, 0.43f), false),
        ("Mat_base",   new Color(0.63f, 0.58f, 0.49f), false),
        ("Mat_trim",   new Color(0.80f, 0.68f, 0.40f), false),
        ("Mat_wood",   new Color(0.33f, 0.21f, 0.12f), false),
        ("Mat_window", new Color(1.00f, 0.65f, 0.25f), true),
    };

    [MenuItem("Assets/Castle/Setup URP Materials")]
    static void Setup()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null) { Debug.LogError("castle_tower.obj を選択してください"); return; }

        string dir = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string matDir = dir + "/Materials";
        if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder(dir, "Materials");

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        foreach (var d in Defs)
        {
            string matPath = $"{matDir}/{d.name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = shader;
            mat.SetColor("_BaseColor", d.color);
            mat.SetColor("_Color", d.color);
            mat.SetFloat("_Smoothness", 0.2f);
            if (d.emissive)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", d.color * 2f);
            }
            EditorUtility.SetDirty(mat);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), d.name), mat);
        }
        AssetDatabase.SaveAssets();
        importer.SaveAndReimport();
        Debug.Log("Castle materials assigned (" + matDir + ")");
    }
}
#endif
