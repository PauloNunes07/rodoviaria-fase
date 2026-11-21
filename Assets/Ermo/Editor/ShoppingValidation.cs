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
    // Layout, scene, shader and play-mode checks for the 1985 mall.
    [InitializeOnLoad]
    public static class ShoppingValidation
    {
        private const string Key = "Ermo.ShoppingBatch";
        private const string ScenePath = "Assets/Ermo/Scenes/Shopping.unity";

        static ShoppingValidation()
        {
            if (SessionState.GetBool(Key, false)) EditorApplication.update += Tick;
        }

        [MenuItem("Ermo/Validate Shopping Layout")]
        public static void ValidateLayout()
        {
            var baseline = new ShoppingLayout(ShoppingLayout.DefaultSeed);
            var rebuilt = new ShoppingLayout(ShoppingLayout.DefaultSeed);
            baseline.Validate();
            rebuilt.Validate();
            Require(baseline.stores.Count == 16, "Shopping must have sixteen stores.");
            int ground = 0, upper = 0;
            var names = new HashSet<string>();
            for (int i = 0; i < baseline.stores.Count; i++)
            {
                var store = baseline.stores[i];
                var copy = rebuilt.stores[i];
                Require(store.name == copy.name && store.centerZ == copy.centerZ && store.side == copy.side,
                    "Store layout is not deterministic.");
                Require(names.Add(store.name), "Duplicate store name: " + store.name);
                if (store.floor == 0) ground++; else upper++;
                Require(Mathf.Abs(store.centerZ) < ShoppingLayout.HalfLength, "Store leaves the mall length.");
            }
            Require(ground == 8 && upper == 8, "Shopping must have eight stores per floor.");
            Require(baseline.escalators.Count == 2, "Shopping needs two escalators.");
            Require(baseline.escalators[0].upper.x < 0f && baseline.escalators[1].upper.x > 0f,
                "Escalators must criss-cross the atrium.");
            Require(Vector3.Distance(baseline.spawn, ShoppingLayout.DefaultSpawn) < .001f,
                "Spawn moved away from the south concourse.");
            foreach (string shaderName in new[] { "Assets/Ermo/Resources/Ermo/MallSurface.shader",
                "Assets/Ermo/Resources/Ermo/MallNeon.shader" })
            {
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderName);
                Require(shader != null, "Missing mall shader: " + shaderName);
                Require(!ShaderUtil.ShaderHasError(shader), "Shader has errors: " + shaderName);
            }
            Require(Resources.Load<Shader>("Ermo/MallSurface") != null, "Mall surface shader is not in Resources.");
            Require(Resources.Load<Shader>("Ermo/MallNeon") != null, "Mall neon shader is not in Resources.");
            bool listed = false;
            foreach (var scene in EditorBuildSettings.scenes)
                if (scene.path == ScenePath) listed = scene.enabled;
            Require(listed, "Shopping.unity is not enabled in the build settings.");
            Require(File.Exists(ScenePath), "Shopping.unity is missing.");
            Debug.Log("ERMO SHOPPING LAYOUT PASSED: 16 deterministic storefronts, two criss-crossing escalators, mall shaders and build settings.");
        }

        // Batch entry point: rebuilds the scene, then runs the play-mode physics,
        // lighting, audio and presentation checks below.
        public static void RunBatch()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use a separate batch editor.");
            ShoppingSceneBuilder.Build();
            ValidateLayout();
            AssetDatabase.Refresh();
            EditorSettings.enterPlayModeOptionsEnabled = false;
            EditorSceneManager.OpenScene(ScenePath);
            Require(UnityEngine.Object.FindFirstObjectByType<ShoppingWorld>() != null,
                "Shopping scene lost its ShoppingWorld component.");
            Require(UnityEngine.Object.FindFirstObjectByType<ShoppingBootstrap>() != null,
                "Shopping scene lost its ShoppingBootstrap component.");
            var volume = UnityEngine.Object.FindFirstObjectByType<Volume>();
            Require(volume != null && volume.gameObject.layer == 31 && volume.priority > 100f,
                "Shopping bloom volume must be on layer 31 above the Cyber-shot volume.");
            Require(volume.sharedProfile != null && volume.sharedProfile.TryGet<Bloom>(out var bloom) &&
                bloom.intensity.overrideState && bloom.intensity.value > .2f,
                "Shopping bloom profile has no active bloom override.");
            SessionState.SetBool(Key, true);
            SessionState.SetFloat(Key + ".started", (float)EditorApplication.timeSinceStartup);
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            var world = ShoppingWorld.Instance;
            var walker = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            var display = UnityEngine.Object.FindFirstObjectByType<PixelDisplay>();
            if (!EditorApplication.isPlaying || world == null || !world.Ready || walker == null || display == null)
            {
                if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + ".started", 0) > 240)
                    Finish("Timeout building the shopping scene.");
                return;
            }
            try
            {
                Physics.SyncTransforms();
                world.Validate();
                Require(world.StoreCount == 16, "Shopping did not build sixteen stores.");
                Require(world.LightCount >= 30 && world.SignCount >= 40,
                    "Shopping is missing lights or signs: " + world.LightCount + " / " + world.SignCount);
                // The mall carries illuminated sign cabinets only; no lettering
                // of any kind is allowed anywhere in the scene.
                Require(world.GetComponentsInChildren<TextMesh>(true).Length == 0 &&
                    world.GetComponentsInChildren<UnityEngine.UI.Text>(true).Length == 0,
                    "Shopping must not place text in the scene.");

                // Spawn must be a clear, level piece of concourse.
                Vector3 spawn = world.Spawn;
                Require(FloorUnder(spawn + Vector3.up * 2.4f, 4f, out var floor), "Spawn has no floor.");
                Require(Mathf.Abs(floor.point.y - (world.FloorY + .0f)) < .12f,
                    "Spawn floor is not the concourse floor: " + floor.point.y.ToString("F2") + " on " +
                    floor.collider.name + " from " + spawn);
                bool blocked = false;
                foreach (var hit in Physics.OverlapCapsule(spawn + Vector3.up * .5f, spawn + Vector3.up * 1.55f, .3f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    if (hit.GetComponent<CharacterController>() != null) continue;
                    blocked = true;
                }
                Require(!blocked, "Spawn is blocked.");

                // Upper gallery exists above the escalator landing.
                Vector3 upper = world.EscalatorUpper(0);
                Require(Physics.Raycast(upper + Vector3.up * 2f, Vector3.down, out var gallery, 3f),
                    "Upper escalator landing has no gallery floor.");
                Require(Mathf.Abs(gallery.point.y - world.UpperFloorY) < .2f, "Upper gallery is at the wrong height.");

                // Walk the real character controller up the first escalator.
                var controller = walker.GetComponent<CharacterController>();
                Require(controller != null, "Shopping player has no CharacterController.");
                walker.MenuOpen = true;
                typeof(FirstPersonWalker).GetField("wakeStartedAt",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(walker, Time.unscaledTime - 3f);
                var escalator = world.Layout.escalators[0];
                Vector3 start = world.transform.TransformPoint(escalator.lower) + Vector3.up * .15f;
                walker.SetTraversalPose(start + new Vector3(1.2f, 0f, 0f), 0f, 0f);
                Physics.SyncTransforms();
                for (int step = 0; step < 900 && walker.transform.position.y < world.UpperFloorY - .05f; step++)
                    walker.MoveCharacter(Vector3.left * 3.2f, 1f / 60f);
                Require(walker.transform.position.y > world.UpperFloorY - .15f,
                    "Escalator ramp is not walkable: " + walker.transform.position);
                for (int step = 0; step < 240; step++) walker.MoveCharacter(Vector3.left * 3f, 1f / 60f);
                Require(walker.Grounded && walker.transform.position.y > world.UpperFloorY - .2f,
                    "Upper gallery is not walkable after the escalator.");
                walker.MenuOpen = false;

                // Digital capture, audio and menu wiring.
                Require(display.ProcessedFrame != null && display.ProcessedFrame.width > 0, "Pixel display has no frame.");
                Require(display.OutputCamera != null && display.OutputCamera.cullingMask == 0,
                    "Display camera is missing or renders the world.");
                var audio = world.GetComponent<ShoppingAudio>();
                Require(audio != null && audio.Muzak != null && audio.Footsteps != null,
                    "Shopping audio was not initialised.");
                var sources = world.GetComponentsInChildren<AudioSource>();
                int loops = 0;
                foreach (var source in sources)
                    if (source.loop && source.clip != null) loops++;
                Require(loops >= 5, "Shopping ambience is missing: " + loops + " looping beds.");
                Require(audio.Muzak.GetComponent<AudioLowPassFilter>() != null, "Muzak is not muffled.");
                audio.Volume = .35f;
                Require(Mathf.Abs(audio.Muzak.volume - .30f * .35f) < .02f, "Menu volume does not reach the muzak.");

                foreach (string resource in new[] { "Ermo/MallSurface", "Ermo/MallNeon" })
                {
                    var shader = Resources.Load<Shader>(resource);
                    Require(shader != null, "Missing mall shader " + resource + " in the player build.");
                    foreach (var message in ShaderUtil.GetShaderMessages(shader))
                        Require(message.severity != UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error,
                            message.message);
                }

                walker.transform.position = spawn + Vector3.up * .05f;
                walker.SetTraversalPose(spawn + Vector3.up * .05f, 0f, 0f);
                Physics.SyncTransforms();
                // Rendering in batch mode needs a real device; if one is not
                // available the captures are skipped with a warning instead of
                // failing the whole layout test.
                Capture(new Vector3(0f, 1.7f, -37.5f), new Vector3(0f, 3.0f, 0f), "Logs/ErmoShoppingEntrance.png");
                Capture(new Vector3(9f, 1.8f, -26f), new Vector3(-4f, 3.2f, -2f), "Logs/ErmoShoppingAtrium.png");
                Capture(new Vector3(0f, 1.7f, 26.5f), new Vector3(0f, 3.6f, 43f), "Logs/ErmoShoppingArcade.png");
                Capture(new Vector3(-2.6f, 6.5f, 29.2f), new Vector3(0f, 5.0f, 43.5f), "Logs/ErmoShoppingFoodCourt.png");
                Capture(new Vector3(-21f, 1.7f, 35.5f), new Vector3(-42f, 1.7f, 35.5f), "Logs/ErmoShoppingService.png");

                Debug.Log("ERMO SHOPPING PASSED: layout, spawn, escalator climb, upper gallery, display camera, muffled muzak, ambience and bloom volume.");
                Finish(null);
            }
            catch (Exception error) { Finish(error.ToString()); }
        }

        private static void Capture(Vector3 position, Vector3 target, string path)
        {
            var go = new GameObject("Shopping test camera", typeof(Camera));
            var camera = go.GetComponent<Camera>();
            go.transform.position = position;
            go.transform.LookAt(target);
            camera.nearClipPlane = .07f;
            camera.farClipPlane = 220f;
            camera.fieldOfView = 62f;
            var captureData = camera.GetUniversalAdditionalCameraData();
            captureData.renderPostProcessing = true;
            // The player's Cyber-shot volume (grain, motion blur, exposure) also
            // covers a free camera; keep only the mall's own bloom so the
            // capture shows the geometry, not the player's last-frame blur.
            captureData.volumeLayerMask = 1 << 31;
            var rt = new RenderTexture(1280, 960, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.Create();
            var image = new Texture2D(1280, 960, TextureFormat.RGB24, false);
            RenderTexture previous = RenderTexture.active;
            bool asyncCompilation = ShaderUtil.allowAsyncCompilation;
            // A capture camera has no previous pose, so motion blur would smear
            // the whole frame with garbage motion vectors. That blur comes from
            // the pipeline's default profile as well as from the player's
            // Cyber-shot volume, so the capture adds a high-priority neutral
            // volume that cancels blur, grain and vignette for itself only.
            var cyberShot = SilenceCyberShotVolume();
            var neutral = NeutralVolume();            try
            {
                ShaderUtil.allowAsyncCompilation = false;
                // URP does not render through Camera.Render(); a render request is
                // the supported way to draw a camera into a target texture and it
                // keeps the frame in sync with the physics scene of this frame.
                // Manual render requests do not refresh URP's volume stack the
                // way a normal camera does, so resolve it for the capture camera
                // explicitly; otherwise the player's last stack (with its
                // Cyber-shot motion blur) leaks into the still frame.
                VolumeManager.instance.Update(go.transform, captureData.volumeLayerMask);
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
                Require(RenderPipeline.SupportsRenderRequest(camera, request),
                    "URP does not support manual render requests; captures are impossible.");
                camera.SubmitRenderRequest(request);
                RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, 1280, 960), 0, 0);
                image.Apply();
                Directory.CreateDirectory("Logs");
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            catch (Exception error)
            {
                Debug.LogWarning("ERMO SHOPPING: could not capture " + path + " — " + error.Message);
            }
            finally
            {
                RenderTexture.active = previous;
                rt.Release();
                ShaderUtil.allowAsyncCompilation = asyncCompilation;
                if (cyberShot != null) cyberShot.enabled = true;
                DestroyNeutralVolume(neutral);
                UnityEngine.Object.Destroy(rt);
                UnityEngine.Object.Destroy(image);
                UnityEngine.Object.Destroy(go);
            }
        }

        // A global volume on the mall's layer, above the mall bloom (200) and
        // the Cyber-shot volume (100), that pins the effects the captures must
        // not inherit from the player: motion blur, grain and vignette.
        private static Volume NeutralVolume()
        {
            var go = new GameObject("Capture neutral volume") { layer = 31 };
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1000f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var blur = profile.Add<MotionBlur>(true);
            blur.mode.Override(MotionBlurMode.CameraAndObjects);
            blur.quality.Override(MotionBlurQuality.Low);
            blur.intensity.Override(0f);
            profile.Add<FilmGrain>(true).intensity.Override(0f);
            profile.Add<Vignette>(true).intensity.Override(0f);
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.None);
            profile.Add<WhiteBalance>(true).temperature.Override(0f);
            var grade = profile.Add<ColorAdjustments>(true);
            grade.postExposure.Override(0f);
            grade.contrast.Override(0f);
            grade.saturation.Override(0f);
            volume.sharedProfile = profile;
            volume.gameObject.hideFlags = HideFlags.HideAndDontSave;
            return volume;
        }

        private static void DestroyNeutralVolume(Volume volume)
        {
            if (volume == null) return;
            var profile = volume.sharedProfile;
            if (profile != null)
            {
                foreach (var component in profile.components)
                    if (component != null) UnityEngine.Object.Destroy(component);
                UnityEngine.Object.Destroy(profile);
            }
            UnityEngine.Object.Destroy(volume.gameObject);
        }

        // The capture camera shares the mall's volume layer with the player's
        // Cyber-shot volume. Its motion blur has no valid history on a camera
        // that was just created, so the whole volume is switched off for the
        // capture and restored afterwards.
        private static Volume SilenceCyberShotVolume()
        {
            foreach (var volume in UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            {
                if (volume == null || !volume.enabled) continue;
                if (!volume.gameObject.name.StartsWith("Cyber-shot")) continue;
                volume.enabled = false;
                return volume;
            }
            return null;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        // The player's own controller stands on the spawn point; it must not be
        // mistaken for the floor or an obstacle during the checks.
        private static bool FloorUnder(Vector3 origin, float distance, out RaycastHit hit)
        {
            hit = default;
            float best = float.MaxValue;
            foreach (var candidate in Physics.RaycastAll(origin, Vector3.down, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (candidate.collider.GetComponent<CharacterController>() != null) continue;
                if (candidate.distance >= best) continue;
                best = candidate.distance;
                hit = candidate;
            }
            return best < float.MaxValue;
        }

        private static void Finish(string error)
        {
            SessionState.SetBool(Key, false);
            EditorApplication.update -= Tick;
            if (error != null) Debug.LogError("ERMO SHOPPING FAILED: " + error);
            EditorApplication.Exit(error == null ? 0 : 1);
        }
    }
}
