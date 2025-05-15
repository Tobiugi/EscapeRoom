using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyAI : MonoBehaviour
{
    public Transform playerHead; 
    private NavMeshAgent agent;
    public float safeDistance = 2f; 
    private bool gameOver = false;
    public GameObject gameOverScreen;
    public GameObject deathCanvas;
    public float delayBeforeMenu = 3f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!gameOver && playerHead != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerHead.position);

            if (distanceToPlayer > safeDistance)
            {
                Vector3 targetPosition = new Vector3(playerHead.position.x, transform.position.y, playerHead.position.z);
                agent.SetDestination(targetPosition);
            }
            else
            {
                agent.ResetPath();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !gameOver)
        {
            gameOver = true;
            Debug.Log("Gracz zgin¹³!");

            if (deathCanvas != null)
                deathCanvas.SetActive(true);

            StartCoroutine(LoadMenuAfterDelay());
        }
    }

    IEnumerator LoadMenuAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeMenu);
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}