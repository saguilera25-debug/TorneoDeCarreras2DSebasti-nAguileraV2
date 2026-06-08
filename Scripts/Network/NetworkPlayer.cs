using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class NetworkPlayer : NetworkBehaviour, IPlayerLeft
{
    public static NetworkPlayer Local { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public override void Spawned()
    {
        if (Object.HasInputAuthority)
        {
            Local = this;
            Debug.Log("Spawneamos nuestro propio auto");
        }
        else
        {
            TopDownCarController topDownCarController = GetComponent<TopDownCarController>();

            topDownCarController.carSpriteRenderer.sprite = topDownCarController.remoteCarSprite;
            
            Debug.Log("Spawneamos otro auto del jugador");
        }
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (player == Object.InputAuthority)
        {
            Runner.Despawn(Object);
        }
    }
}
