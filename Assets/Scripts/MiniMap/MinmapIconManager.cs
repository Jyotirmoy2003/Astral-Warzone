using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class MinmapIconManager : MonoBehaviour
{
    [SerializeField] GameObject miniMapCamera;
    [SerializeField] GameObject myIcon;
    [SerializeField] GameObject EnemyIcon;
    [Header("Layers")]
    [SerializeField] LayerMask showMinimapLayer;
    [SerializeField] LayerMask hideMinimapLayer;
    [Tooltip("Minimum seconds between 'I'm shooting' RPCs (the icon stays visible for iconShowTime anyway)")]
    [SerializeField] float shootRpcInterval = 0.5f;
    [SerializeField] float iconShowTime = 1f;
    private PhotonView pv;
    private float nextShootRpcTime;

    void Awake()
    {
        //Cache in Awake: RPCs can arrive before Start() runs on a freshly spawned remote player
        pv = GetComponent<PhotonView>();
    }

    void Start()
    {
        if (pv.IsMine)
        {
            myIcon.SetActive(true);
            EnemyIcon.SetActive(false);
            miniMapCamera.SetActive(true);

            myIcon.layer = LayerFromMask(showMinimapLayer);
            EnemyIcon.layer = LayerFromMask(hideMinimapLayer);

            PlayerMachanics.A_PlayerShooting += PlayerShooting;
        }
        else
        {
            myIcon.layer = LayerFromMask(hideMinimapLayer);
            EnemyIcon.layer = LayerFromMask(showMinimapLayer);
            myIcon.SetActive(false);
            EnemyIcon.SetActive(false);
            miniMapCamera.SetActive(false);
        }
    }

    void OnDisable()
    {
        PlayerMachanics.A_PlayerShooting -= PlayerShooting;
    }

    [PunRPC]
    void ShowEnemyIcon(bool show)
    {
        if (!show || pv == null || pv.IsMine || EnemyIcon == null) return;

        //Show the shooter on everyone else's minimap, then hide it again after a short time
        EnemyIcon.SetActive(true);
        CancelInvoke(nameof(HideEnemyicon));
        Invoke(nameof(HideEnemyicon), iconShowTime);
    }

    void HideEnemyicon()
    {
        if (EnemyIcon) EnemyIcon.SetActive(false);
    }

    void PlayerShooting(bool isShooting)
    {
        //A_PlayerShooting(false) fires every frame while not shooting. Only send "shooting" and throttle it,
        //because hiding is handled locally by the timer above
        if (!isShooting || pv == null || !pv.IsMine || Time.time < nextShootRpcTime) return;

        nextShootRpcTime = Time.time + shootRpcInterval;
        pv.RPC(nameof(ShowEnemyIcon), RpcTarget.Others, true);
    }


    //GameObject.layer needs a layer index (0-31), not a LayerMask bit value
    static int LayerFromMask(LayerMask mask)
    {
        int bits = mask.value;
        for (int i = 0; i < 32; i++)
            if ((bits & (1 << i)) != 0) return i;
        return 0;
    }
}
