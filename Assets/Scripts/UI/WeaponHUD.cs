using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Weapon bar for the local player, part of the UI prefab ("UI/Weapon HUD").
/// Each gun gets a slot with its icon, key number and name, and the gun in hand is highlighted.
/// Driven by PlayerMachanics: Show() on spawn, Select() on gun switch, Hide() when the player is destroyed.
/// Icons are matched to guns by a keyword in the gun's GameObject name (see the Icons list in the Inspector).
/// </summary>
public class WeaponHUD : MonoBehaviour
{
    [System.Serializable]
    public class IconEntry
    {
        [Tooltip("Matched (case-insensitive) against the gun GameObject name, e.g. 'pistol' matches 'Gun 1-Pistol'")]
        public string keyword;
        public Sprite icon;
        public string displayName;
    }

    [SerializeField] GameObject bar;
    [SerializeField] List<WeaponSlotUI> slots = new List<WeaponSlotUI>();
    [SerializeField] IconEntry[] icons;

    [Header("Look")]
    [SerializeField] float selectedScale = 1.12f;
    [SerializeField] float animSpeed = 14f;
    [SerializeField] Color backgroundNormal = new Color(0.07f, 0.09f, 0.13f, 0.55f);
    [SerializeField] Color backgroundSelected = new Color(0.06f, 0.32f, 0.48f, 0.85f);
    [SerializeField] Color accent = new Color(0.31f, 0.78f, 1f, 1f);
    [SerializeField] Color iconNormal = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] Color iconSelected = Color.white;
    [SerializeField] Color textNormal = new Color(1f, 1f, 1f, 0.5f);

    static WeaponHUD instance;
    static int pendingSelection;
    int selected = -1;
    int activeCount;

    #region Public API
    public static void Show(Gun[] guns, int selectedIndex)
    {
        if (instance == null)
        {
            Debug.LogWarning("WeaponHUD: no 'Weapon HUD' in the scene's UI prefab. Run Tools > Astral Warzone > Add HUD Elements to UI Prefab");
            return;
        }
        if (guns == null || guns.Length == 0) return;
        instance.Setup(guns);
        instance.SetSelected(selectedIndex, true);
    }

    public static void Select(int index)
    {
        pendingSelection = index;
        if (instance != null && instance.bar.activeSelf) instance.SetSelected(index, false);
    }

    public static void Hide()
    {
        if (instance != null && instance.bar != null) instance.bar.SetActive(false);
    }
    #endregion

    void Awake()
    {
        instance = this;
        if (bar) bar.SetActive(false); //hidden until the local player spawns
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Setup(Gun[] guns)
    {
        bar.SetActive(true);

        //More guns than prefab slots: clone the first slot
        while (slots.Count < guns.Length && slots.Count > 0)
            slots.Add(Instantiate(slots[0], slots[0].transform.parent));

        for (int i = 0; i < slots.Count; i++)
        {
            bool used = i < guns.Length;
            slots[i].gameObject.SetActive(used);
            if (!used) continue;

            string gunName = guns[i] ? guns[i].name : "";
            IconEntry entry = FindIcon(gunName);
            string label = entry != null && !string.IsNullOrEmpty(entry.displayName) ? entry.displayName : CleanName(gunName);
            slots[i].Set(i + 1, entry != null ? entry.icon : null, label);
        }
        activeCount = Mathf.Min(guns.Length, slots.Count);
        selected = -1;
    }

    void SetSelected(int index, bool instant)
    {
        if (index < 0 || index >= activeCount) index = Mathf.Clamp(pendingSelection, 0, Mathf.Max(0, activeCount - 1));
        selected = index;
        if (instant) ApplyVisuals(1f);
    }

    void Update()
    {
        if (selected < 0 || !bar.activeSelf) return;
        ApplyVisuals(1f - Mathf.Exp(-animSpeed * Time.unscaledDeltaTime));
    }

    void ApplyVisuals(float t)
    {
        for (int i = 0; i < activeCount; i++)
        {
            bool on = i == selected;
            WeaponSlotUI s = slots[i];
            s.transform.localScale = Vector3.Lerp(s.transform.localScale, Vector3.one * (on ? selectedScale : 1f), t);
            s.background.color = Color.Lerp(s.background.color, on ? backgroundSelected : backgroundNormal, t);
            s.icon.color = Color.Lerp(s.icon.color, on ? iconSelected : iconNormal, t);
            s.accentBar.color = Color.Lerp(s.accentBar.color, on ? accent : Color.clear, t);
            s.keyLabel.color = Color.Lerp(s.keyLabel.color, on ? accent : textNormal, t);
            s.nameLabel.color = Color.Lerp(s.nameLabel.color, on ? Color.white : textNormal, t);
        }
    }

    IconEntry FindIcon(string gunName)
    {
        if (icons == null) return null;
        string n = gunName.ToLowerInvariant();
        foreach (IconEntry e in icons)
            if (e != null && !string.IsNullOrEmpty(e.keyword) && n.Contains(e.keyword.ToLowerInvariant())) return e;
        return null;
    }

    static string CleanName(string gunName)
    {
        int dash = gunName.LastIndexOf('-');
        return (dash >= 0 ? gunName.Substring(dash + 1) : gunName).Trim().ToUpperInvariant();
    }
}
