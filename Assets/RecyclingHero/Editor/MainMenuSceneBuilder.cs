using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RecyclingHero.Editor
{
    /// <summary>
    /// One-click Main Menu generator. Run via: Tools &gt; Recycling Hero &gt; Build Main Menu.
    /// Creates a menu with Start, Instructions and Quit, plus an instructions panel.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("Tools/Recycling Hero/Build Main Menu")]
        public static void BuildMainMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera for the menu (dark background)
            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            var camComp = cam.AddComponent<Camera>();
            camComp.clearFlags = CameraClearFlags.SolidColor;
            camComp.backgroundColor = new Color(0.10f, 0.20f, 0.12f);
            camComp.fieldOfView = 60f;
            cam.AddComponent<AudioListener>();

            // Ambient light so nothing is pitch black
            RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

            // UI
            GameObject canvasGO = new GameObject("UI");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGO.AddComponent<GraphicRaycaster>();

            CreateEventSystem();

            var loader = canvasGO.AddComponent<SceneLoader>();

            // Title
            MakeText(canvasGO.transform, "Title", "RECYCLING HERO", new Vector2(0f, 240f), 72, new Color(0.4f, 0.9f, 0.5f));
            MakeText(canvasGO.transform, "Subtitle", "A Circular Economy Game", new Vector2(0f, 170f), 32, Color.white);
            MakeText(canvasGO.transform, "Theme", "Theme 5: Reduce, Reuse, Recycle", new Vector2(0f, 120f), 22, new Color(0.8f, 0.8f, 0.8f));

            // Buttons
            MakeButton(canvasGO.transform, "StartButton", "Start Game", new Vector2(0f, 0f), () => loader.Load("RecyclingHero"));
            MakeButton(canvasGO.transform, "InstructionsButton", "How to Play", new Vector2(0f, -90f), () => { });
            MakeButton(canvasGO.transform, "QuitButton", "Quit", new Vector2(0f, -180f), () => QuitGame());

            // Instructions panel (hidden by default)
            GameObject instructions = MakePanel(canvasGO.transform, "InstructionsPanel");
            MakeText(instructions.transform, "InstTitle", "HOW TO PLAY", new Vector2(0f, 260f), 56, new Color(0.4f, 0.9f, 0.5f));
            MakeText(instructions.transform, "InstBody",
                "WASD  - Move\n" +
                "Mouse - Look around\n" +
                "E     - Pick up / drop waste\n" +
                "Esc   - Pause\n\n" +
                "Collect waste and drop each piece into the correct bin:\n" +
                "  Blue   = Plastic\n" +
                "  Orange = Paper\n" +
                "  Green  = Glass\n" +
                "  Brown  = Organic\n\n" +
                "Correct drops earn +100. Wrong drops cost 25.\n" +
                "Recycle all waste before time runs out to win!",
                new Vector2(0f, -20f), 28, Color.white);
            MakeButton(instructions.transform, "BackButton", "Back", new Vector2(0f, -320f), () => instructions.SetActive(false));
            instructions.SetActive(false);

            // Hook up instructions button to show the panel
            var instButton = GameObject.Find("InstructionsButton").GetComponent<Button>();
            instButton.onClick.RemoveAllListeners();
            instButton.onClick.AddListener(() => instructions.SetActive(true));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log($"Main Menu built and saved to {ScenePath}.");
        }

        [MenuItem("Tools/Recycling Hero/Add Both Scenes To Build Settings")]
        public static void AddBothToBuildSettings()
        {
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/RecyclingHero.unity", true)
            };
            Debug.Log("Added MainMenu and RecyclingHero to Build Settings.");
        }

        private static void CreateEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static Text MakeText(Transform parent, string name, string content, Vector2 pos, int size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(900f, size + 30f);
            rect.anchoredPosition = pos;
            return text;
        }

        private static Button MakeButton(Transform parent, string name, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.5f, 0.9f);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(320f, 70f);
            rect.anchoredPosition = pos;
            MakeText(go.transform, "Label", label, Vector2.zero, 30, Color.white).rectTransform.sizeDelta = new Vector2(320f, 70f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = img;
            button.onClick.AddListener(onClick);
            return button;
        }

        private static GameObject MakePanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var img = panel.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.85f);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return panel;
        }
    }
}
