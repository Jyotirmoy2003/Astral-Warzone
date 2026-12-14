using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds the "Weapon HUD" and "Night Vision Hint" elements to the in-game UI prefab.
/// Runs once automatically after scripts compile if they are missing. Re-run (it skips parts that already exist):
/// Tools > Astral Warzone > Add HUD Elements to UI Prefab. After that, edit layout and colors in the prefab as usual.
/// </summary>
[InitializeOnLoad]
public static class HudPrefabBuilder
{
    const string PrefabPath = "Assets/Prefabs/Level bits/UI.prefab";
    const string IconFolder = "Assets/Sprite/Weapons/";
    const string SessionKey = "AstralWarzone.HudPrefabBuilder.Checked";
    const string FontPath = "Assets/Sprite/Orbitron-VariableFont_wght SDF.asset"; //same sci-fi font as other HUD labels

    static readonly Vector2 SlotSize = new Vector2(170f, 84f);

    static HudPrefabBuilder()
    {
        EditorApplication.delayCall += AutoRun;
    }

    static void AutoRun()
    {
        if (SessionState.GetBool(SessionKey, false)) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += AutoRun;
            return;
        }
        SessionState.SetBool(SessionKey, true);

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null) return;
        if (prefab.GetComponentInChildren<WeaponHUD>(true) && prefab.GetComponentInChildren<NightVisionHint>(true)) return;
        AddToPrefab();
    }

    [MenuItem("Tools/Astral Warzone/Add HUD Elements to UI Prefab")]
    public static void AddToPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            bool changed = false;
            if (!root.GetComponentInChildren<WeaponHUD>(true)) { BuildWeaponHud(root.transform); changed = true; }
            if (!root.GetComponentInChildren<NightVisionHint>(true)) { BuildNightVisionHint(root.transform); changed = true; }

            if (changed)
            {
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                Debug.Log($"HudPrefabBuilder: added Weapon HUD / Night Vision Hint to {PrefabPath}");
            }
            else Debug.Log("HudPrefabBuilder: UI prefab already has Weapon HUD and Night Vision Hint");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #region Weapon HUD
    static void BuildWeaponHud(Transform canvasRoot)
    {
        RectTransform container = Stretch(NewRect("Weapon HUD", canvasRoot));
        WeaponHUD hud = container.gameObject.AddComponent<WeaponHUD>();

        RectTransform bar = NewRect("Bar", container);
        bar.anchorMin = bar.anchorMax = new Vector2(1f, 0f);
        bar.pivot = new Vector2(1f, 0f);
        bar.anchoredPosition = new Vector2(-32f, 32f);
        HorizontalLayoutGroup layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.LowerRight;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = bar.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        //Player prefab has 3 guns: pistol, SMG, sniper (WeaponHUD clones slot 1 if a prefab has more)
        string[] defaults = { "pistol", "smg", "sniper" };
        WeaponSlotUI[] slots = new WeaponSlotUI[defaults.Length];
        for (int i = 0; i < defaults.Length; i++)
            slots[i] = BuildSlot(bar, i + 1, Icon(defaults[i]), defaults[i].ToUpperInvariant());

        SerializedObject so = new SerializedObject(hud);
        so.FindProperty("bar").objectReferenceValue = bar.gameObject;
        SerializedProperty slotList = so.FindProperty("slots");
        slotList.arraySize = slots.Length;
        for (int i = 0; i < slots.Length; i++) slotList.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];

        (string keyword, string file, string label)[] icons =
        {
            ("pistol", "pistol", "PISTOL"), ("smg", "smg", "SMG"), ("snip", "sniper", "SNIPER"), ("rifle", "rifle", "RIFLE"),
        };
        SerializedProperty iconList = so.FindProperty("icons");
        iconList.arraySize = icons.Length;
        for (int i = 0; i < icons.Length; i++)
        {
            SerializedProperty e = iconList.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("keyword").stringValue = icons[i].keyword;
            e.FindPropertyRelative("icon").objectReferenceValue = Icon(icons[i].file);
            e.FindPropertyRelative("displayName").stringValue = icons[i].label;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static WeaponSlotUI BuildSlot(Transform parent, int key, Sprite icon, string label)
    {
        RectTransform slotRt = NewRect("Slot " + key, parent);
        slotRt.sizeDelta = SlotSize;
        slotRt.pivot = new Vector2(0.5f, 0f); //selected slot grows upward

        WeaponSlotUI slot = slotRt.gameObject.AddComponent<WeaponSlotUI>();
        slot.background = slotRt.gameObject.AddComponent<Image>();
        slot.background.color = new Color(0.07f, 0.09f, 0.13f, 0.55f);
        slot.background.raycastTarget = false;

        RectTransform accent = NewRect("Accent", slotRt);
        accent.anchorMin = new Vector2(0f, 0f);
        accent.anchorMax = new Vector2(1f, 0f);
        accent.pivot = new Vector2(0.5f, 0f);
        accent.sizeDelta = new Vector2(0f, 4f);
        slot.accentBar = accent.gameObject.AddComponent<Image>();
        slot.accentBar.color = Color.clear;
        slot.accentBar.raycastTarget = false;

        RectTransform iconRt = NewRect("Icon", slotRt);
        iconRt.anchorMin = new Vector2(0.08f, 0.24f);
        iconRt.anchorMax = new Vector2(0.95f, 0.92f);
        iconRt.offsetMin = iconRt.offsetMax = Vector2.zero;
        slot.icon = iconRt.gameObject.AddComponent<Image>();
        slot.icon.sprite = icon;
        slot.icon.preserveAspect = true;
        slot.icon.raycastTarget = false;
        slot.icon.color = new Color(1f, 1f, 1f, 0.35f);

        slot.keyLabel = Label("Key", slotRt, key.ToString(), 20f, TextAlignmentOptions.TopLeft);
        RectTransform keyRt = slot.keyLabel.rectTransform;
        keyRt.anchorMin = keyRt.anchorMax = keyRt.pivot = new Vector2(0f, 1f);
        keyRt.anchoredPosition = new Vector2(8f, -4f);
        keyRt.sizeDelta = new Vector2(30f, 26f);

        slot.nameLabel = Label("Name", slotRt, label, 14f, TextAlignmentOptions.BottomRight);
        slot.nameLabel.characterSpacing = 4f;
        RectTransform nameRt = slot.nameLabel.rectTransform;
        nameRt.anchorMin = new Vector2(0f, 0f);
        nameRt.anchorMax = new Vector2(1f, 0f);
        nameRt.pivot = new Vector2(0.5f, 0f);
        nameRt.anchoredPosition = new Vector2(-8f, 7f);
        nameRt.sizeDelta = new Vector2(-16f, 20f);

        return slot;
    }
    #endregion

    #region Night vision hint
    static void BuildNightVisionHint(Transform canvasRoot)
    {
        RectTransform container = Stretch(NewRect("Night Vision Hint", canvasRoot));
        NightVisionHint hint = container.gameObject.AddComponent<NightVisionHint>();

        //Sits just above the weapon bar, bottom-right
        RectTransform panel = NewRect("Hint", container);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1f, 0f);
        panel.anchoredPosition = new Vector2(-32f, 140f);
        panel.sizeDelta = new Vector2(290f, 40f);
        Image bg = panel.gameObject.AddComponent<Image>();
        bg.color = new Color(0.07f, 0.09f, 0.13f, 0.55f);
        bg.raycastTarget = false;

        RectTransform badge = NewRect("Key Badge", panel);
        badge.anchorMin = badge.anchorMax = badge.pivot = new Vector2(0f, 0.5f);
        badge.anchoredPosition = new Vector2(6f, 0f);
        badge.sizeDelta = new Vector2(30f, 30f);
        Image badgeImg = badge.gameObject.AddComponent<Image>();
        badgeImg.color = new Color(1f, 1f, 1f, 0.85f);
        badgeImg.raycastTarget = false;
        TMP_Text keyText = Label("Key", badge, "N", 20f, TextAlignmentOptions.Center);
        keyText.color = new Color(0.07f, 0.09f, 0.13f, 1f);
        Stretch(keyText.rectTransform);

        TMP_Text title = Label("Title", panel, "NIGHT VISION", 16f, TextAlignmentOptions.MidlineLeft);
        title.characterSpacing = 4f;
        RectTransform titleRt = title.rectTransform;
        titleRt.anchorMin = titleRt.anchorMax = titleRt.pivot = new Vector2(0f, 0.5f);
        titleRt.anchoredPosition = new Vector2(46f, 0f);
        titleRt.sizeDelta = new Vector2(150f, 30f);

        TMP_Text state = Label("State", panel, "OFF", 16f, TextAlignmentOptions.MidlineRight);
        state.color = new Color(1f, 1f, 1f, 0.6f);
        RectTransform stateRt = state.rectTransform;
        stateRt.anchorMin = stateRt.anchorMax = stateRt.pivot = new Vector2(1f, 0.5f);
        stateRt.anchoredPosition = new Vector2(-10f, 0f);
        stateRt.sizeDelta = new Vector2(100f, 30f);

        panel.gameObject.SetActive(false); //NightVisionHint turns it on only on maps with night vision

        SerializedObject so = new SerializedObject(hint);
        so.FindProperty("nightVision").objectReferenceValue = canvasRoot.GetComponentInChildren<NightVision>(true);
        so.FindProperty("hintRoot").objectReferenceValue = panel.gameObject;
        so.FindProperty("keyBadge").objectReferenceValue = badgeImg;
        so.FindProperty("stateLabel").objectReferenceValue = state;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    #endregion

    #region Helpers
    static Sprite Icon(string file)
    {
        string path = IconFolder + file + ".png";
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (!s) Debug.LogWarning($"HudPrefabBuilder: sprite not found at {path} (is it imported as Sprite?)");
        return s;
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer; //UI layer
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    static RectTransform Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    static TMP_Text Label(string name, Transform parent, string text, float size, TextAlignmentOptions align)
    {
        TextMeshProUGUI label = NewRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (!font) font = TMP_Settings.defaultFontAsset;
        if (font) label.font = font;
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyles.Bold;
        label.alignment = align;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }
    #endregion
}
