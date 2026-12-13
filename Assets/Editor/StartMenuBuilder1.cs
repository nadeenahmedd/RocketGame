// Put this file in a folder named "Editor" (e.g. Assets/Editor/StartMenuBuilder.cs).
// Requires StartMenuController.cs somewhere in Assets/. Then run: Tools > Create Start Menu
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

public static class StartMenuBuilder
{
    [MenuItem("Tools/Create Start Menu")]
    public static void Build()
    {
        // ---- Canvas ----
        var canvasGO = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Create Start Menu");
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Dark space-like background
        var bg = new GameObject("Background", typeof(Image));
        bg.transform.SetParent(canvasGO.transform, false);
        Stretch(bg.GetComponent<RectTransform>());
        bg.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.10f, 1f);

        // ---- Panels ----
        var mainPanel = MakePanel(canvasGO.transform, "MainPanel");
        MakeLabel(mainPanel.transform, "MY ROCKET GAME", 96);   // <- change your title here
        var playBtn = MakeButton(mainPanel.transform, "Play");
        var settingsBtn = MakeButton(mainPanel.transform, "Settings");
        var quitBtn = MakeButton(mainPanel.transform, "Quit");

        var settingsPanel = MakePanel(canvasGO.transform, "SettingsPanel");
        MakeLabel(settingsPanel.transform, "SETTINGS", 72);
        MakeLabel(settingsPanel.transform, "Volume", 36);
        var slider = MakeSlider(settingsPanel.transform);
        var toggle = MakeToggle(settingsPanel.transform, "Fullscreen");
        var backBtn = MakeButton(settingsPanel.transform, "Back");
        settingsPanel.SetActive(false);

        // ---- Controller ----
        var managerGO = new GameObject("MenuManager", typeof(StartMenuController));
        Undo.RegisterCreatedObjectUndo(managerGO, "Create Start Menu");
        var menu = managerGO.GetComponent<StartMenuController>();

        var so = new SerializedObject(menu);
        so.FindProperty("mainPanel").objectReferenceValue = mainPanel;
        so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
        so.FindProperty("volumeSlider").objectReferenceValue = slider;
        so.FindProperty("fullscreenToggle").objectReferenceValue = toggle;
        so.ApplyModifiedProperties();

        // ---- Button wiring ----
        UnityEventTools.AddPersistentListener(playBtn.onClick, new UnityAction(menu.PlayGame));
        UnityEventTools.AddPersistentListener(settingsBtn.onClick, new UnityAction(menu.OpenSettings));
        UnityEventTools.AddPersistentListener(quitBtn.onClick, new UnityAction(menu.QuitGame));
        UnityEventTools.AddPersistentListener(backBtn.onClick, new UnityAction(menu.CloseSettings));

        // ---- EventSystem (needed for clicks) ----
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            Undo.RegisterCreatedObjectUndo(es, "Create Start Menu");
        }

        Selection.activeGameObject = canvasGO;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Start menu created. Set 'Game Scene Name' on MenuManager and add both scenes to Build Settings.");
    }

    // ---------- helpers ----------

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static GameObject MakePanel(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        var layout = go.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 30;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        return go;
    }

    static Text MakeLabel(Transform parent, string text, int size)
    {
        var go = new GameObject(text + "_Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(1200, size + 30);
        var t = go.GetComponent<Text>();
        t.text = text;
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return t;
    }

    static Button MakeButton(Transform parent, string label)
    {
        var go = DefaultControls.CreateButton(new DefaultControls.Resources());
        go.name = label + "Button";
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 90);
        var txt = go.GetComponentInChildren<Text>();
        txt.text = label;
        txt.fontSize = 40;
        return go.GetComponent<Button>();
    }

    static Slider MakeSlider(Transform parent)
    {
        var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.name = "VolumeSlider";
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 40);
        var s = go.GetComponent<Slider>();
        s.minValue = 0f;
        s.maxValue = 1f;
        s.value = 0.8f;
        return s;
    }

    static Toggle MakeToggle(Transform parent, string label)
    {
        var go = DefaultControls.CreateToggle(new DefaultControls.Resources());
        go.name = label + "Toggle";
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 40);
        var txt = go.GetComponentInChildren<Text>();
        txt.text = label;
        txt.fontSize = 32;
        txt.color = Color.white;
        return go.GetComponent<Toggle>();
    }
}
