using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ermo.Editor
{
    // Rebuilds Shopping.unity from code so the scene stays small and reviewable.
    // The mall itself is still created at runtime by ShoppingWorld.
    public static class ShoppingSceneBuilder
    {
        private const string ScenePath = "Assets/Ermo/Scenes/Shopping.unity";
        private const string ProfilePath = "Assets/Ermo/Settings/ShoppingBloom.asset";
        private const string LensShaderPath = "Assets/Ermo/Shaders/PixelLens.shader";

        [MenuItem("Ermo/Build Shopping Scene")]
        public static void Build()
        {
            var lensShader = AssetDatabase.LoadAssetAtPath<Shader>(LensShaderPath);
            if (lensShader == null) throw new InvalidOperationException("Missing " + LensShaderPath);
            var profile = LoadOrCreateProfile();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var root = new GameObject("Shopping");
            root.AddComponent<ShoppingWorld>();
            var bootstrap = root.AddComponent<ShoppingBootstrap>();

            var volumeObject = new GameObject("Mall bloom");
            volumeObject.transform.SetParent(root.transform, false);
            volumeObject.layer = 31;
            var volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 200f;
            volume.sharedProfile = profile;

            // PixelDisplay needs a real display camera; it reconfigures it at runtime.
            var cameraObject = new GameObject("Display 1 output");
            cameraObject.transform.SetParent(root.transform, false);
            var camera = cameraObject.AddComponent<Camera>();
            camera.cullingMask = 0;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.depth = 1;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("outputCamera").objectReferenceValue = camera;
            serialized.FindProperty("lensShader").objectReferenceValue = lensShader;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.30f, .27f, .32f) * 1.45f;
            RenderSettings.fog = false;
            RenderSettings.skybox = null;

            Directory.CreateDirectory("Assets/Ermo/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("ERMO SHOPPING SCENE BUILT: " + ScenePath);
        }

        public static void BuildFromBatch()
        {
            if (!Application.isBatchMode) throw new System.InvalidOperationException("Use a separate batch editor.");
            Build();
        }

        private static VolumeProfile LoadOrCreateProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile == null)
            {
                Directory.CreateDirectory("Assets/Ermo/Settings");
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }
            // VolumeProfile.Add only appends to the component list; the object has
            // to be registered as a sub-asset or the profile serialises a null
            // slot and the bloom silently disappears.
            profile.components.RemoveAll(component => component == null);
            if (!profile.TryGet<Bloom>(out var bloom))
            {
                bloom = ScriptableObject.CreateInstance<Bloom>();
                bloom.name = "Bloom";
                bloom.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                profile.components.Add(bloom);
                AssetDatabase.AddObjectToAsset(bloom, profile);
            }
            bloom.active = true;
            // A dense 1985 interior has a lot of near-white surface: at .42 with
            // a 1.02 threshold the glow spread over the whole frame and lifted
            // every black in the building to grey. Keep the neon halo, drop the
            // veiling glare.
            bloom.intensity.Override(.26f);
            bloom.threshold.Override(1.15f);
            bloom.scatter.Override(.55f);
            bloom.tint.Override(new Color(1f, .86f, .78f));
            bloom.highQualityFiltering.Override(true);
            EditorUtility.SetDirty(bloom);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static void AddToBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(scene => string.IsNullOrEmpty(scene.path) || !File.Exists(scene.path));
            scenes.RemoveAll(scene => scene.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
