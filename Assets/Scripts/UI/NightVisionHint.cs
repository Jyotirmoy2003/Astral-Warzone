using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// "[N] NIGHT VISION  OFF/ON" prompt in the UI prefab ("UI/Night Vision Hint").
/// It is only shown on maps where the UI prefab's NightVision has haveNightVision = true (set per map as a prefab override).
/// </summary>
public class NightVisionHint : MonoBehaviour
{
    [SerializeField] NightVision nightVision;
    [SerializeField] GameObject hintRoot;
    [SerializeField] Image keyBadge;
    [SerializeField] TMP_Text stateLabel;

    [Header("Look")]
    [SerializeField] Color onColor = new Color(0.45f, 1f, 0.45f, 1f);
    [SerializeField] Color offColor = new Color(1f, 1f, 1f, 0.6f);
    [SerializeField] Color emptyColor = new Color(1f, 0.35f, 0.3f, 1f);
    [SerializeField] Color badgeOn = new Color(0.45f, 1f, 0.45f, 0.9f);
    [SerializeField] Color badgeOff = new Color(1f, 1f, 1f, 0.85f);

    int lastState = -1;

    void Start()
    {
        if (!nightVision) nightVision = FindAnyObjectByType<NightVision>();
        hintRoot.SetActive(nightVision != null && nightVision.haveNightVision);
    }

    void Update()
    {
        if (!hintRoot.activeSelf) return;

        int state = !nightVision.IsBatteryLeft() ? 2 : nightVision.IsOn ? 1 : 0;
        if (state == lastState) return;
        lastState = state;

        switch (state)
        {
            case 1: stateLabel.text = "ON"; stateLabel.color = onColor; keyBadge.color = badgeOn; break;
            case 2: stateLabel.text = "NO BATTERY"; stateLabel.color = emptyColor; keyBadge.color = offColor; break;
            default: stateLabel.text = "OFF"; stateLabel.color = offColor; keyBadge.color = badgeOff; break;
        }
    }
}
