using System;
using UnityEngine;
using UnityEngine.SceneManagement; // Import SceneManager
using UnityStandardAssets.CrossPlatformInput;

public class ForcedReset : MonoBehaviour
{
    private void Update()
    {
        // If we press the "ResetObject" button...
        if (CrossPlatformInputManager.GetButtonDown("ResetObject"))
        {
            // Reload the scene asynchronously
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        }
    }
}
