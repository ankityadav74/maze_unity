using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Required for Coroutines

public class Goal : MonoBehaviour
{
    public GameObject winUI; // We will assign your "You Win!" Text here

    void Start()
    {
        // Make sure the Win text is hidden when the level starts
        if (winUI != null) winUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Goal reached!");
            StartCoroutine(HandleWinAndTransition());
        }
    }

    IEnumerator HandleWinAndTransition()
    {
        // 1. Show the "You Win!" Text
        if (winUI != null) winUI.SetActive(true);

        // 2. Wait for 2 seconds so the player can read it
        yield return new WaitForSeconds(2f);

        // 3. Figure out what the next scene is
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // 4. Load the next scene (if it exists in Build Settings)
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("You finished the game! Looping back to Level 1.");
            SceneManager.LoadScene(0); 
        }
    }
}