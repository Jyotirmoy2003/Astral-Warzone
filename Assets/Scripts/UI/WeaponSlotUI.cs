using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One slot of the weapon bar (lives in the UI prefab under "Weapon HUD/Bar"). Visuals are driven by WeaponHUD.</summary>
public class WeaponSlotUI : MonoBehaviour
{
    public Image background;
    public Image accentBar;
    public Image icon;
    public TMP_Text keyLabel;
    public TMP_Text nameLabel;

    public void Set(int keyNumber, Sprite iconSprite, string displayName)
    {
        keyLabel.text = keyNumber.ToString();
        nameLabel.text = displayName;
        icon.sprite = iconSprite;
        icon.enabled = iconSprite != null;
    }
}
