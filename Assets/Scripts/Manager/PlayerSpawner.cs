using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System;

public class PlayerSpawner : MonoBehaviour
{
    public static PlayerSpawner instance;
    [SerializeField] GameObject playerPrefab,deathEffect;
    [SerializeField] float respawnTimer=5f;
    private GameObject playerObj;
    public Transform localPlayer;
    [SerializeField] GameEvent onlocalPlayerCached;
    private bool isinitDone=false;


    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        if(PhotonNetwork.IsConnected)
        {
            SpawnPlayer();
        }
    }
    /// <summary>Finds the live player object owned by the given Photon actor (null if dead / not spawned).</summary>
    public Transform GetPlayerTransform(int actorNumber)
    {
        foreach (PlayerDataHolder p in FindObjectsByType<PlayerDataHolder>(FindObjectsSortMode.None))
        {
            if (p.photonView != null && p.photonView.OwnerActorNr == actorNumber)
                return p.playerTransform;
        }
        return null;
    }
  
    public void SpawnPlayer()
    {
        Transform spawnPoint = SpawnManager.instance.getRandomSpawnPoint();
        playerObj=  PhotonNetwork.Instantiate(playerPrefab.name, spawnPoint.position, spawnPoint.rotation);
        playerObj.GetComponent<PlayerMachanics>().ResetHealth();
        
        localPlayer=playerObj.transform;
        // if(!isinitDone)Invoke(nameof(Init),2f);
        // else Init();

    }


    

    public void Die(string damager, int killerActor)
    {
        UIController.instance.desthMessage.text="You Were Killed By "+damager;

        MatchManager.instance.UpdatePlayerSend(PhotonNetwork.LocalPlayer.ActorNumber, 1, 1, PhotonNetwork.LocalPlayer.ActorNumber, killerActor);

        if (playerObj!=null) StartCoroutine(DieCo());
        
    }


    IEnumerator DieCo()
    {
        PhotonNetwork.Instantiate(deathEffect.name,playerObj.transform.position,Quaternion.identity);
        PhotonNetwork.Destroy(playerObj);
        playerObj = null;
        UIController.instance.deathScreen.SetActive(true);

        yield return new WaitForSeconds(respawnTimer);

        UIController.instance.deathScreen.SetActive(false);
        //Only spawn the player when the state is playeing //not match end
        if(MatchManager.instance.state==MatchManager.GameState.Playing && playerObj==null)
            SpawnPlayer();
    }

   
}
