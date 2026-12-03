#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class FlashlightConeGenerator
{
    [MenuItem("Tools/Generate Pixel Flashlight Cone")]
    static void Generate()
    {
        const int length = 96;          // cone length in pixels
        const float halfAngle = 30f;    // half of the cone's opening angle
        const int bands = 3;            // number of brightness steps
        const bool dither = true;       // checkerboard-style transitions between bands
        const float ppu = 32f;          // set to YOUR sprites' Pixels Per Unit

        int width = Mathf.CeilToInt(2f * length * Mathf.Tan(halfAngle * Mathf.Deg2Rad)) + 2;
        if (width % 2 == 1) width++;

        var tex = new Texture2D(width, length, TextureFormat.RGBA32, false);
        int[,] bayer = { { 0, 8, 2, 10 }, { 12, 4, 14, 6 }, { 3, 11, 1, 9 }, { 15, 7, 13, 5 } };
        float cx = width / 2f;

        for (int y = 0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = x + 0.5f - cx;
                float dy = y + 0.5f;                       // the tip is at the bottom
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(Mathf.Abs(dx), dy) * Mathf.Rad2Deg;

                Color c = Color.clear;
                if (dist <= length && ang <= halfAngle)
                {
                    float v = 1f - dist / length;
                    float scaled = v * bands;
                    float level;
                    if (dither)
                    {
                        float threshold = (bayer[x & 3, y & 3] + 0.5f) / 16f;
                        level = Mathf.Floor(scaled + threshold) / bands;
                    }
                    else
                    {
                        level = Mathf.Ceil(scaled) / bands;
                    }
                    level = Mathf.Clamp01(level);
                    if (level > 0f) c = new Color(level, level, level, 1f);
                }
                tex.SetPixel(x, y, c);
            }
        }

        string path = "Assets/FlashlightCone.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;   // pivot at the cone tip
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        Debug.Log("Created Assets/FlashlightCone.png");
    }
}
#endif