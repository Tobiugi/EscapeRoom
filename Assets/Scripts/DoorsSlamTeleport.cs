using UnityEngine;

public class DoorsSlamTeleport : MonoBehaviour
{
    public Transform enemy;
    public Transform playerHead;
    public float teleportDistance = 3f;
    private bool hasTeleported = false;
    
    public GameObject door;
    public Vector3 closedRotation = new Vector3(0, 90, 0);  
    public float rotationSpeed = 5f;  
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTeleported) 
        {
            Debug.Log("Gracz wszedł w strefę teleportacji!");
            TeleportEnemy();
            hasTeleported = true; 
            CloseDoor();  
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
            Debug.Log("Wrócił przed gracza: " + newPosition);
        }
    }

    void CloseDoor()
    {
        if (door != null)
        {
            Debug.Log("Zamykanie drzwi..."); 
            StartCoroutine(RotateDoor(door.transform, door.transform.rotation.eulerAngles, closedRotation, rotationSpeed));
        }
        else
        {
            Debug.LogWarning("Brak przypisanych drzwi do skryptu!"); 
        }
    }

    private System.Collections.IEnumerator RotateDoor(Transform doorTransform, Vector3 startRotation, Vector3 endRotation, float speed)
    {
        float step = 0f;

        while (step < 1f)
        {
            step += Time.deltaTime * speed; 
            doorTransform.rotation = Quaternion.Euler(Vector3.Lerp(startRotation, endRotation, step)); 
            Debug.Log("Rotacja drzwi: " + doorTransform.rotation.eulerAngles);
            yield return null;
        }

        doorTransform.rotation = Quaternion.Euler(endRotation); 
        Debug.Log("Drzwi zamknięte. Końcowa rotacja: " + doorTransform.rotation.eulerAngles);
    }
}

