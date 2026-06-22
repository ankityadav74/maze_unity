using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Required for Coroutines

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    private Vector3 target;

    public GameObject gameOverUI; // We will assign your "Game Over!" Text here

    void Start()
    {
        target = pointB.position;
        // Make sure the Game Over text is hidden when the level starts
        if (gameOverUI != null) gameOverUI.SetActive(false);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointA.position) < 0.1f)
            target = pointB.position;
        else if (Vector3.Distance(transform.position, pointB.position) < 0.1f)
            target = pointA.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Hit by Enemy!");
            StartCoroutine(HandleGameOver());
        }
    }

    IEnumerator HandleGameOver()
    {
        // 1. Show the "Game Over!" Text
        if (gameOverUI != null) gameOverUI.SetActive(true);

        // 2. Pause the game slightly before restarting
        Time.timeScale = 0f; // This stops the player and enemies from moving
        yield return new WaitForSecondsRealtime(2f); 
        Time.timeScale = 1f; // Unpause time

        // 3. Reload the current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}