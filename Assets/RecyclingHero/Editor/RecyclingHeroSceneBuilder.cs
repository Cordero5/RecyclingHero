using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RecyclingHero.Editor
{
    /// <summary>
    /// One-click scene generator. Run via: Tools &gt; Recycling Hero &gt; Build Game Scene.
    /// Creates the entire playable scene (ground, player, camera, bins, waste, UI)
    /// with all references pre-wired, then saves it as Assets/Scenes/RecyclingHero.unity.
    /// </summary>
    public static class RecyclingHeroSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/RecyclingHero.unity";

        [MenuItem("Tools/Recycling Hero/Build Game Scene")]
        public static void BuildGameScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // --- Ground ---
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(40f, 1f, 40f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("GroundMat", new Color(0.36f, 0.68f, 0.36f));

            // --- Player ---
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1f, 10f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 1f, 0f);
            CreateCapsuleVisual(player.transform, "Body", new Vector3(0f, 1.1f, 0f), 0.35f, 1.2f, new Color(0.25f, 0.45f, 0.9f));
            CreateCapsuleVisual(player.transform, "Head", new Vector3(0f, 2.1f, 0f), 0.28f, 0.3f, new Color(0.95f, 0.85f, 0.7f));
            var playerController = player.AddComponent<RecyclingHero.PlayerController>();

            // --- Camera (as child of player, so follow is trivial) ---
            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            var camComp = cam.AddComponent<Camera>();
            camComp.fieldOfView = 60f;
            camComp.nearClipPlane = 0.1f;
            camComp.farClipPlane = 200f;
            cam.AddComponent<AudioListener>();
            cam.transform.SetParent(player.transform, false);
            playerController.cameraTransform = cam.transform;
            playerController.mouseSensitivity = 2f;

            // --- Lighting ---
            GameObject sun = new GameObject("Directional Light");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.color = new Color(1f, 0.98f, 0.9f);
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.5f, 0.5f, 0.5f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

            // --- Bins ---
            CreateBin("Bin_Plastic", WasteType.Plastic, new Vector3(-8f, 0f, -6f), new Color(0.2f, 0.55f, 0.9f));
            CreateBin("Bin_Paper", WasteType.Paper, new Vector3(8f, 0f, -6f), new Color(0.9f, 0.6f, 0.2f));
            CreateBin("Bin_Glass", WasteType.Glass, new Vector3(-8f, 0f, 6f), new Color(0.4f, 0.8f, 0.5f));
            CreateBin("Bin_Organic", WasteType.Organic, new Vector3(8f, 0f, 6f), new Color(0.55f, 0.35f, 0.2f));

            // --- Waste items (12, mixed) ---
            CreateWaste("Waste_Plastic_1", WasteType.Plastic, new Vector3(-5f, 0.5f, 3f));
            CreateWaste("Waste_Plastic_2", WasteType.Plastic, new Vector3(2f, 0.5f, -2f));
            CreateWaste("Waste_Plastic_3", WasteType.Plastic, new Vector3(-2f, 0.5f, -8f));
            CreateWaste("Waste_Paper_1", WasteType.Paper, new Vector3(5f, 0.5f, 2f));
            CreateWaste("Waste_Paper_2", WasteType.Paper, new Vector3(-7f, 0.5f, -3f));
            CreateWaste("Waste_Paper_3", WasteType.Paper, new Vector3(3f, 0.5f, 7f));
            CreateWaste("Waste_Glass_1", WasteType.Glass, new Vector3(7f, 0.5f, -3f));
            CreateWaste("Waste_Glass_2", WasteType.Glass, new Vector3(-4f, 0.5f, 7f));
            CreateWaste("Waste_Glass_3", WasteType.Glass, new Vector3(0f, 0.5f, -5f));
            CreateWaste("Waste_Organic_1", WasteType.Organic, new Vector3(6f, 0.5f, 5f));
            CreateWaste("Waste_Organic_2", WasteType.Organic, new Vector3(-6f, 0.5f, 5f));
            CreateWaste("Waste_Organic_3", WasteType.Organic, new Vector3(4f, 0.5f, -6f));

            CreateEventSystem();

            // --- Managers ---
            GameObject managers = new GameObject("GameManager");
            var gm = managers.AddComponent<RecyclingHero.GameManager>();
            gm.player = playerController;
            managers.AddComponent<RecyclingHero.AudioManager>();

            // --- UI ---
            var ui = BuildUI();
            gm.ui = ui;

            // --- Save scene ---
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            Debug.Log($"Recycling Hero scene built and saved to {ScenePath}. Open Tools > Recycling Hero > Add To Build Settings to include it.");
        }

        [MenuItem("Tools/Recycling Hero/Add To Build Settings")]
        public static void AddToBuildSettings()
        {
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/RecyclingHero.unity", true)
            };
            Debug.Log("Added RecyclingHero scene to Build Settings. Open File > Build Settings to confirm.");
        }

        private static void CreateBin(string name, WasteType type, Vector3 pos, Color color)
        {
            GameObject bin = new GameObject(name);
            bin.transform.position = pos;
            bin.AddComponent<BoxCollider>();

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(bin.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            body.transform.localScale = new Vector3(1f, 1.5f, 1f);
            body.GetComponent<Renderer>().sharedMaterial = MakeMaterial(name + "_Mat", color);

            var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lid.name = "Lid";
            lid.transform.SetParent(bin.transform, false);
            lid.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            lid.transform.localScale = new Vector3(1.2f, 0.2f, 1.2f);
            lid.GetComponent<Renderer>().sharedMaterial = MakeMaterial(name + "_LidMat", Darken(color));

            var binScript = bin.AddComponent<RecyclingHero.RecyclingBin>();
            binScript.acceptedType = type;
        }

        private static void CreateWaste(string name, WasteType type, Vector3 pos)
        {
            GameObject waste = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            waste.name = name;
            waste.transform.position = pos;
            waste.transform.localScale = Vector3.one * 0.4f;
            waste.GetComponent<Renderer>().sharedMaterial = MakeMaterial(name + "_Mat", WasteColor(type));
            var w = waste.AddComponent<RecyclingHero.WasteItem>();
            w.type = type;
        }

        private static Color WasteColor(WasteType type)
        {
            switch (type)
            {
                case WasteType.Plastic: return new Color(0.3f, 0.55f, 0.9f);
                case WasteType.Paper: return new Color(0.9f, 0.9f, 0.85f);
                case WasteType.Glass: return new Color(0.5f, 0.8f, 0.6f);
                case WasteType.Organic: return new Color(0.6f, 0.4f, 0.25f);
                default: return Color.gray;
            }
        }

        private static Color Darken(Color c) => new Color(c.r * 0.6f, c.g * 0.6f, c.b * 0.6f);

        private static void CreateCapsuleVisual(Transform parent, string name, Vector3 localPos, float radius, float height, Color color)
        {
            GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = name;
            capsule.transform.SetParent(parent, false);
            capsule.transform.localPosition = localPos;
            capsule.transform.localScale = new Vector3(radius * 2f, height, radius * 2f);
            capsule.GetComponent<Renderer>().sharedMaterial = MakeMaterial(name + "_Mat", color);
            Object.DestroyImmediate(capsule.GetComponent<Collider>());
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name = name;
            mat.color = color;
            mat.SetFloat("_Metallic", 0.0f);
            mat.SetFloat("_Smoothness", 0.2f);
            return mat;
        }

        private static RecyclingHero.UIManager BuildUI()
        {
            GameObject canvasGO = new GameObject("UI");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGO.AddComponent<GraphicRaycaster>();

            // --- HUD ---
            GameObject hud = new GameObject("HUD");
            hud.transform.SetParent(canvasGO.transform, false);
            var hudImage = hud.AddComponent<Image>();
            hudImage.color = new Color(0f, 0f, 0f, 0.35f);
            var hudRect = hud.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(1f, 1f);
            hudRect.pivot = new Vector2(0.5f, 1f);
            hudRect.anchoredPosition = new Vector2(0f, 0f);
            hudRect.sizeDelta = new Vector2(0f, 90f);

            var ui = canvasGO.AddComponent<RecyclingHero.UIManager>();
            ui.hudPanel = hud;
            ui.scoreText = MakeText(hud.transform, "ScoreText", "Score: 0", new Vector2(-700f, 0f), TextAnchor.MiddleLeft, 32, Color.white);
            ui.timeText = MakeText(hud.transform, "TimeText", "Time: 03:00", new Vector2(0f, 0f), TextAnchor.MiddleCenter, 32, Color.white);
            ui.wasteText = MakeText(hud.transform, "WasteText", "Waste: 0/12", new Vector2(700f, 0f), TextAnchor.MiddleRight, 32, Color.white);
            ui.carryText = MakeText(hud.transform, "CarryText", "Press E to pick up", new Vector2(0f, -55f), TextAnchor.MiddleCenter, 24, new Color(1f, 0.9f, 0.4f));

            // --- Toast ---
            GameObject toast = new GameObject("Toast");
            toast.transform.SetParent(canvasGO.transform, false);
            var toastImg = toast.AddComponent<Image>();
            toastImg.color = new Color(0f, 0f, 0f, 0.6f);
            var toastRect = toast.GetComponent<RectTransform>();
            toastRect.anchorMin = toastRect.anchorMax = new Vector2(0.5f, 0.75f);
            toastRect.sizeDelta = new Vector2(600f, 60f);
            toastRect.anchoredPosition = Vector2.zero;
            ui.toastPanel = toast;
            ui.toastText = MakeText(toast.transform, "ToastText", "", Vector2.zero, TextAnchor.MiddleCenter, 28, Color.white);

            // --- Pause ---
            GameObject pause = MakePanel(canvasGO.transform, "PausePanel");
            var pauseTitle = MakeText(pause.transform, "PauseTitle", "PAUSED", new Vector2(0f, 150f), TextAnchor.MiddleCenter, 60, Color.white);
            ui.pausePanel = pause;
            ui.resumeButton = MakeButton(pause.transform, "ResumeButton", "Resume", new Vector2(0f, 30f), "Resume");
            ui.quitButton = MakeButton(pause.transform, "QuitButton", "Quit", new Vector2(0f, -60f), "Quit");
            ui.ShowPause();
            pause.SetActive(false);

            // --- End ---
            GameObject end = MakePanel(canvasGO.transform, "EndPanel");
            ui.endPanel = end;
            ui.endTitle = MakeText(end.transform, "EndTitle", "", new Vector2(0f, 150f), TextAnchor.MiddleCenter, 64, Color.white);
            ui.endStats = MakeText(end.transform, "EndStats", "", new Vector2(0f, 40f), TextAnchor.MiddleCenter, 32, Color.white);
            ui.restartButton = MakeButton(end.transform, "RestartButton", "Play Again", new Vector2(0f, -70f), "Restart");
            ui.endQuitButton = MakeButton(end.transform, "EndQuitButton", "Menu", new Vector2(0f, -150f), "Quit");

            return ui;
        }

        private static Text MakeText(Transform parent, string name, string content, Vector2 anchoredPos, TextAnchor anchor, int fontSize, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(400f, fontSize + 20f);
            rect.anchoredPosition = anchoredPos;
            return text;
        }

        private static Button MakeButton(Transform parent, string name, string label, Vector2 pos, string action)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.5f, 0.9f);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(240f, 60f);
            rect.anchoredPosition = pos;
            var text = MakeText(go.transform, "Label", label, Vector2.zero, TextAnchor.MiddleCenter, 28, Color.white);
            text.rectTransform.sizeDelta = new Vector2(240f, 60f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = img;
            button.onClick.AddListener(() => OnButton(action));
            return button;
        }

        private static void CreateEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        private static void OnButton(string action)
        {
            var gm = Object.FindObjectOfType<RecyclingHero.GameManager>();
            if (gm == null) return;
            if (action == "Resume") gm.Resume();
            else if (action == "Restart") gm.Restart();
            else if (action == "Quit") gm.QuitToMenu();
        }

        private static GameObject MakePanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var img = panel.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.75f);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return panel;
        }
    }
}
