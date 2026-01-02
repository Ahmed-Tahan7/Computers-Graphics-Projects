using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public class DirectorScript : MonoBehaviour
{
    public static DirectorScript Instance;

    [Header("Assets & References")]
    public GameObject skeletonPrefab;
    public Transform player;

    [Header("Audio Settings")]
    public AudioClip[] respawnSounds;    // Keep this for random spawn noises

    [Header("Gameplay UI")]
    public GameObject killAlertUI;
    public TMP_Text enemyCountText;
    public TMP_Text timerText;
    // Crosshair removed

    [Header("Game Over / Win UI")]
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Settings")]
    public float timeLimit = 300f;
    public float spawnInterval = 10f;
    public float spawnRadius = 10f;
    public float killRange = 2.5f;

    private float spawnTimer;
    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. Reset Game State
        Time.timeScale = 1;
        isGameOver = false;

        // 2. Hide UI Panels
        if (killAlertUI != null) killAlertUI.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        // 3. Lock Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (isGameOver) return;

        // --- TIMER ---
        timeLimit -= Time.deltaTime;
        if (timerText != null) timerText.text = Mathf.Ceil(Mathf.Max(0, timeLimit)).ToString();

        if (timeLimit <= 0)
        {
            timeLimit = 0;
            PlayerDied();
        }

        // --- ENEMY SPAWNING ---
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnSkeleton();
            spawnTimer = 0f;
        }

        // --- UI & INPUT ---
        bool isAnyEnemyClose = false;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemyCountText != null) enemyCountText.text = "Enemies: " + enemies.Length;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(player.position, enemy.transform.position);
            if (distance <= killRange) isAnyEnemyClose = true;
        }

        if (killAlertUI != null) killAlertUI.SetActive(isAnyEnemyClose);

        if (Input.GetKeyDown(KeyCode.K) && isAnyEnemyClose)
        {
            KillCloseSkeletons(enemies);
        }
    }

    // --- LOGIC FUNCTIONS ---

    void SpawnSkeleton()
    {
        Vector3 randomPoint = Random.insideUnitSphere * spawnRadius;
        Vector3 targetPos = player.position + randomPoint;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPos, out hit, 5.0f, NavMesh.AllAreas))
        {
            GameObject newSkeleton = Instantiate(skeletonPrefab, hit.position, Quaternion.identity);

            SkeletonAI ai = newSkeleton.GetComponent<SkeletonAI>();
            if (ai != null) ai.player = player;

            // --- PLAY RANDOM RESPAWN SOUND (Independent of AudioSource) ---
            if (respawnSounds.Length > 0)
            {
                int randomIndex = Random.Range(0, respawnSounds.Length);
                AudioClip randomClip = respawnSounds[randomIndex];
                AudioSource.PlayClipAtPoint(randomClip, newSkeleton.transform.position);
            }
        }
    }

    void KillCloseSkeletons(GameObject[] enemies)
    {
        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(player.position, enemy.transform.position);
            if (dist <= killRange)
            {
                SkeletonAI ai = enemy.GetComponent<SkeletonAI>();
                if (ai != null) ai.Die();
            }
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex + 1 < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(currentSceneIndex + 1);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    // --- GAME OVER LOGIC ---

    public void PlayerDied()
    {
        if (isGameOver) return;
        isGameOver = true;

        HideGameplayUI();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }
        EndGameCommon();
        Debug.Log("Game Over");
    }

    public void PlayerWon()
    {
        if (isGameOver) return;
        isGameOver = true;

        HideGameplayUI();
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            winPanel.transform.SetAsLastSibling();
        }
        EndGameCommon();
    }

    void EndGameCommon()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void HideGameplayUI()
    {
        if (killAlertUI != null) killAlertUI.SetActive(false);
        if (enemyCountText != null) enemyCountText.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}