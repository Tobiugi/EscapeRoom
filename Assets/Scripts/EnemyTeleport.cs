using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTeleport : MonoBehaviour
{
    public Transform enemy; 
    public Transform playerHead; 
    public float teleportDistance = 3f; 
    private bool hasTeleported = false; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTeleported) 
        {
            TeleportEnemy();
            hasTeleported = true; 
        }
    }

    void TeleportEnemy()
    {
        if (playerHead != null && enemy != null)
        {
            Vector3 forwardDirection = playerHead.forward;
            forwardDirection.y = 0;

            Vector3 newPosition = playerHead.position + forwardDirection * teleportDistance;

            enemy.position = newPosition;
        }
    }
}
