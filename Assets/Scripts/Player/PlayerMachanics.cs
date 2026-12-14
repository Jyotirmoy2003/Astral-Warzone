using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using System.Linq;
using System;
using Jy_Util;

public class PlayerMachanics : MonoBehaviourPunCallbacks
{
    
   

    [SerializeField] GameObject bulletImpact,playerHitImpact;
    [SerializeField] SliderBar slider;
    [SerializeField] GameEvent healthChangeEvent;
    [SerializeField] float maxHeat=10f,coolRate=4f,overheatCoolRate=5f;
    [SerializeField] float muzzleFlashDuration=0.05f;
    [SerializeField] Animator gunAnimator;
    [SerializeField] Gun[] allGuns;
    [SerializeField] float health, adsZoomSpeed = 5f;
    [SerializeField] GameObject playerObj;
    [SerializeField] Transform modelGunPoint, gunHolder, adsOut, adsIn;
    [SerializeField] Struct_Skin_mat[] allSkins;
    [SerializeField] AudioSource gotHitAudio;
    [Range(1,6)]
    [SerializeField] float ImmunTime=5f;
    [Header("Damage")]
    [SerializeField] int headshotDamageMultiplier = 3;
    

    private float curretHealth;
    private float muzzleCounter=0;
    private Ray ray;
    private RaycastHit hit;
    private int selectedGun=0;
    private float shotCounter=0;
    private float heatCounter=0;
    private bool IsOverHeated=false;
    private PhotonView pv;
    private Camera cam;
    private PlayerController pc;
    private MouseLook mouseLook;
    private bool isImmun=false;
    public static Action<bool> A_PlayerShooting;





    void Start()
    {
        pv=GetComponent<PhotonView>();
        cam = Camera.main;
        //Only the owner announces its gun. Remote copies just show the default locally until the owner tells them
        //(a remote copy sending SetGun(0) to All used to reset the owner's gun whenever someone joined)
        if (photonView.IsMine) pv.RPC(nameof(SetGun), RpcTarget.All, selectedGun);
        else SetGun(selectedGun);

        if(photonView.IsMine)
        {
            WeaponHUD.Show(allGuns, selectedGun);
            mouseLook = GetComponent<MouseLook>();
            pc = gameObject.GetComponent<PlayerController>();
            playerObj.SetActive(false);
            slider.SetMax(maxHeat);
            slider.SetValue(heatCounter);
            ResetHealth();
            
        }else{
            gunHolder.parent=modelGunPoint;
            gunHolder.localPosition=Vector3.zero;
            gunHolder.localRotation=Quaternion.identity;
        }
        ActivateImmun();
        
    }

    
   
    void Update()
    {
        if (!photonView.IsMine) return;
        ShootInput();
       ChangeGun();
    }

    void ChangeGun()
    {
        //Number keys: 1,2,3... (top row or numpad) select a gun directly
        for (int i = 0; i < allGuns.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                RequestGun(i);
                return;
            }
        }

        //Mouse wheel cycles
        float scroll = Input.GetAxisRaw("Mouse ScrollWheel");
        if (scroll > 0f) RequestGun((selectedGun + 1) % allGuns.Length);
        else if (scroll < 0f) RequestGun((selectedGun - 1 + allGuns.Length) % allGuns.Length);
    }

    void RequestGun(int index)
    {
        if (index == selectedGun) return; //already holding it, don't replay the switch animation
        pv.RPC(nameof(SetGun), RpcTarget.All, index);
    }

    //Tell a player who just joined which gun we are holding
    public override void OnPlayerEnteredRoom(Photon.Realtime.Player newPlayer)
    {
        if (photonView.IsMine) photonView.RPC(nameof(SetGun), newPlayer, selectedGun);
    }

    void OnDestroy()
    {
        if (photonView != null && photonView.IsMine) WeaponHUD.Hide();
    }

    void SwitchGun()
    {
        foreach(Gun item in allGuns)
        {
            item.gameObject.SetActive(false);
        }
        gunAnimator.SetTrigger("Switch");
        allGuns[selectedGun].gameObject.SetActive(true);
        allGuns[selectedGun].muzzleFlash.SetActive(false);
        slider=allGuns[selectedGun].bar;
        heatCounter = 0;
        if (photonView.IsMine) WeaponHUD.Select(selectedGun);
    }

    void ShootInput()
    {
         if(!IsOverHeated)
        {
            if(Input.GetMouseButtonDown(0) && shotCounter<=0) Shoot();
            if (Input.GetMouseButton(0) && allGuns[selectedGun].IsAutomatic && shotCounter <= 0)
            {
                Shoot();
            }
            else
            {
                mouseLook.Recoil(false, 0, 0);
                A_PlayerShooting?.Invoke(false);
            }
            heatCounter-=coolRate*Time.deltaTime;
        }else{ //cool down weapon
            heatCounter-=overheatCoolRate*Time.deltaTime;
            mouseLook.Recoil(false, 0, 0);
        }
        if(heatCounter<=0)
        {
            heatCounter=0;
            IsOverHeated=false;
            UIController.instance.overHeatedText.SetActive(false);
            
        }
        slider.SetValue(heatCounter); //set heat slider

        //set Muzzle Falsh off 
        if(allGuns[selectedGun].muzzleFlash.activeInHierarchy)
        {
            muzzleCounter-=Time.deltaTime;

            if(muzzleCounter<=0)
            {
                allGuns[selectedGun].muzzleFlash.SetActive(false);
            }
        }
        //Scope in
        if(Input.GetMouseButton(1))
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, allGuns[selectedGun].adsZoom,adsZoomSpeed*Time.deltaTime);
            gunHolder.localPosition = Vector3.Lerp(gunHolder.localPosition, adsIn.localPosition, adsZoomSpeed * Time.deltaTime);
        }
        else
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, adsZoomSpeed * Time.deltaTime);
            gunHolder.localPosition = Vector3.Lerp(gunHolder.localPosition, adsOut.localPosition, adsZoomSpeed * Time.deltaTime);
        }

       if(shotCounter>0)
        {
            shotCounter -= Time.deltaTime;
        }

    }

    void Shoot()
    {
        #region  GUN
        //Add Recoil
        mouseLook.Recoil(true, allGuns[selectedGun].recoilX, allGuns[selectedGun].recoilY);
        //Muzzle Flash
        allGuns[selectedGun].muzzleFlash.SetActive(true);
        muzzleCounter=muzzleFlashDuration;
        //if already sound is playing then stop previous
        allGuns[selectedGun].audioSource.Stop();
        allGuns[selectedGun].audioSource.Play();

        shotCounter=allGuns[selectedGun].rateOfFire;
        //add Heat fun
        heatCounter+=allGuns[selectedGun].heatPershot;

        if (heatCounter >= maxHeat)
        {
            heatCounter = maxHeat;
            IsOverHeated = true;
            gunAnimator.SetTrigger("OverHeat");
            UIController.instance.overHeatedText.SetActive(true);
            A_PlayerShooting?.Invoke(false);
        }
        #endregion

        A_PlayerShooting?.Invoke(true);
        //ray cast and check hit
        // Always shoot from the screen center (crosshair), not the mouse position
        ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out hit, allGuns[selectedGun].range))
        {
            

            if (hit.collider.CompareTag("Player"))
                {

                    PhotonNetwork.Instantiate(playerHitImpact.name, hit.point, Quaternion.identity);
                    if (hit.collider.GetComponent<PlayerMachanics>().isImmun) return;
                    //show damage pop
                    if (hit.point.y > (hit.collider.transform.position.y + 0.2f))
                    {
                        //Head shot
                        hit.collider.gameObject.GetComponent<PhotonView>().RPC(nameof(DealDamage), RpcTarget.All, allGuns[selectedGun].damage * headshotDamageMultiplier, photonView.Owner.NickName, photonView.OwnerActorNr);
                        DamagePopup.Create(hit.point + new Vector3(0f, 0.5f, 0f), (int)allGuns[selectedGun].damage * headshotDamageMultiplier, true);
                    }
                    else
                    {
                        //Normal Shot
                        hit.collider.gameObject.GetComponent<PhotonView>().RPC(nameof(DealDamage), RpcTarget.All, allGuns[selectedGun].damage, photonView.Owner.NickName, photonView.OwnerActorNr);
                        DamagePopup.Create(hit.point + new Vector3(0f, 0.5f, 0f), (int)allGuns[selectedGun].damage, false);
                    }

                }else if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(allGuns[selectedGun].damage);
                }
                else
                {
                    Transform tempBulletImpact = ObjectPool.instance.GetBulletImpact().transform;
                    tempBulletImpact.position = hit.point + (hit.normal * 0.002f);
                    tempBulletImpact.rotation = Quaternion.LookRotation(hit.normal, Vector3.up);
                    // StartCoroutine(DeactivateObject(tempBulletImpact.gameObject));
                    //Destroy(Instantiate(bulletImpact, hit.point + (hit.normal * 0.002f), Quaternion.LookRotation(hit.normal, Vector3.up)), 3f);
                }
            
           //DamagePopup.Create(hit.point+new Vector3(0f,0.5f,0f),(int)allGuns[selectedGun].damage,false);
        }

        
    }

    [PunRPC]
    public void DealDamage(float amount, string attackerName, int attackerActor)
    {
        TakeDamage(amount, attackerName, attackerActor);
    }

    void TakeDamage(float amount, string attackerName, int attackerActor)
    {
        if(isImmun) return; //Dont take damage when player just spawned (Immun)
        if(photonView.IsMine)
        {   
            curretHealth-=amount;
           healthChangeEvent.Raise(this,curretHealth);
            if (curretHealth <= 0)
            {
                //update Kill count
                int victimActor = photonView.OwnerActorNr;
                //death for the victim (also posts the kill-feed line), kill for the attacker
                PlayerSpawner.instance.Die(attackerName, attackerActor);
                MatchManager.instance.UpdatePlayerSend(attackerActor, 0, 1, victimActor, attackerActor);
            }
            if (gotHitAudio.isPlaying) return;
            gotHitAudio.Play();

            //show damage Indicator to local player
            Transform attacker = PlayerSpawner.instance.GetPlayerTransform(attackerActor);
            if (attacker != null) UIController.instance.ShowDamageIndicator(attacker);
            
        }
    }

    

    public void Heal(float amount)
    {
        if(!photonView.IsMine) return;
        curretHealth += amount;
        if (curretHealth >= health) curretHealth = health;
       healthChangeEvent.Raise(this,curretHealth);

    }

    public void ResetHealth()
    {
        curretHealth=health;
       healthChangeEvent.Raise(this,curretHealth);
    }

  
    [PunRPC]
    public void SetGun(int gunIndex)
    {
        if(gunIndex<allGuns.Length)
        {
            selectedGun=gunIndex;
            SwitchGun();
        }
    }


    void DisableImmun()
    {
        isImmun=false;
        playerObj.GetComponent<Renderer>().material = allSkins[pv.Owner.ActorNumber % allSkins.Length].lit;
    }

    void ActivateImmun()
    {
        isImmun=true;
        playerObj.GetComponent<Renderer>().material = allSkins[pv.Owner.ActorNumber % allSkins.Length].unlit;
        Invoke(nameof(DisableImmun),ImmunTime);
    }
}
