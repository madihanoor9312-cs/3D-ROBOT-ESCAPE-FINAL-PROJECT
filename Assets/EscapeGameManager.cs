using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EscapeGameManager : MonoBehaviour
{
    [Header("Level & Keys Settings")]
    public int currentLevel = 1;
    public int totalLevels = 3;
    public int totalKeysInLevel = 1;
    public string nextLevelSceneName = "Level2";
    public bool autoLoadNextLevel = false;
    public float nextLevelDelay = 1.5f;
    public float levelTextDuration = 1f;

    [Header("Timer & Chances Settings (Level 3)")]
    public bool enableTimerAndChancesInLevel3Only = true;
    public float levelTimeLimit = 300f;
    public int maxLaserChances = 3;
    public float laserHitCooldown = 0.75f;

    [Header("Game Objects")]
    public GameObject keyObject;
    public GameObject[] levelKeys;
    public Transform doorObject;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;
    public GameObject nextLevelButton;
    public Button restartButton;

    [Header("Sound Settings")]
    public AudioSource sfxSource;
    public AudioClip keyPickupClip;
    public AudioClip doorUnlockClip;
    public AudioClip doorOpenClip;
    public AudioClip laserHitClip;
    public AudioClip winClip;
    public AudioClip gameOverClip;

    [Header("Door 3D Text")]
    public TextMeshPro door3DText;

    [Header("Screen UI Texts")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI keysText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI chancesText;
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI winTitleText;
    public TextMeshProUGUI winSubText;
    public TextMeshProUGUI gameOverText;

    [Header("Door Open Settings")]
    public Vector3 doorOpenOffset = new Vector3(2.5f, 0f, 0f);
    public float doorOpenSpeed = 3f;

    private int collectedKeys = 0;
    private int remainingChances;
    private float remainingTime;
    private float lastLaserHitTime = -10f;
    private bool isGameOver = false;
    private bool nearDoor = false;
    private bool doorOpened = false;
    private bool levelCompleted = false;
    private bool isLevel3 = false;
    private string activeSceneName;
    private Vector3 doorClosedPosition;
    private Vector3 doorTargetPosition;
    private Rigidbody rb;
    private Coroutine levelTextRoutine;

    private bool UsesLevel3Features => !enableTimerAndChancesInLevel3Only || isLevel3;

    void Start()
    {
        activeSceneName = SceneManager.GetActiveScene().name;
        isLevel3 = (activeSceneName == "Level3" || currentLevel == 3);

        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody>();

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        remainingChances = Mathf.Max(1, maxLaserChances);
        remainingTime = Mathf.Max(1f, levelTimeLimit);

        if (doorObject != null)
        {
            doorClosedPosition = doorObject.position;
            doorTargetPosition = doorClosedPosition;
        }

        if (keyObject != null)
            keyObject.SetActive(true);

        if (levelKeys != null)
        {
            for (int i = 0; i < levelKeys.Length; i++)
            {
                if (levelKeys[i] != null)
                    levelKeys[i].SetActive(true);
            }
        }

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (nextLevelButton != null)
        {
            Button nlBtn = nextLevelButton.GetComponent<Button>();
            if (nlBtn != null)
            {
                nlBtn.onClick.RemoveAllListeners();
                nlBtn.onClick.AddListener(LoadNextLevel);
            }

            TextMeshProUGUI btnLabel = nextLevelButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnLabel != null)
            {
                btnLabel.text = "Next Level";
                btnLabel.raycastTarget = false;
            }
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartCurrentScene);
        }

        SetupScreenUI();
        UpdateLevelUI();
        UpdateKeysUI();
        UpdateTimerUI();
        UpdateChancesUI();
        SetInitialDoorAndPrompt();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        if (sfxSource != null)
            sfxSource.PlayOneShot(clip);
        else
            AudioSource.PlayClipAtPoint(clip, transform.position);
    }

    private void SetupScreenUI()
    {
        if (levelText != null)
        {
            levelText.fontSize = 34;
            levelText.alignment = TextAlignmentOptions.Top;
            levelText.textWrappingMode = TextWrappingModes.NoWrap;
            levelText.raycastTarget = false;

            RectTransform rt = levelText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 1f);
                rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -25f);
                rt.sizeDelta = new Vector2(420f, 60f);
            }
        }

        if (keysText != null)
        {
            keysText.gameObject.SetActive(true);
            keysText.fontSize = 28;
            keysText.alignment = TextAlignmentOptions.TopLeft;
            keysText.textWrappingMode = TextWrappingModes.NoWrap;
            keysText.raycastTarget = false;

            RectTransform rt = keysText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(25f, -25f);
                rt.sizeDelta = new Vector2(420f, 55f);
            }
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(UsesLevel3Features);
            timerText.fontSize = 28;
            timerText.alignment = TextAlignmentOptions.TopRight;
            timerText.textWrappingMode = TextWrappingModes.NoWrap;
            timerText.raycastTarget = false;

            RectTransform rt = timerText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-25f, -25f);
                rt.sizeDelta = new Vector2(300f, 55f);
            }
        }

        if (chancesText != null)
        {
            chancesText.gameObject.SetActive(UsesLevel3Features);
            chancesText.fontSize = 32;
            chancesText.alignment = TextAlignmentOptions.BottomLeft;
            chancesText.textWrappingMode = TextWrappingModes.NoWrap;
            chancesText.raycastTarget = false;

            RectTransform rt = chancesText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(25f, 25f);
                rt.sizeDelta = new Vector2(360f, 55f);
            }
        }

        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.fontSize = 24;
            promptText.alignment = TextAlignmentOptions.Center;
            promptText.textWrappingMode = TextWrappingModes.Normal;
            promptText.raycastTarget = false;

            RectTransform rt = promptText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0f, 0.5f);
                rt.anchorMax = new Vector2(1f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.offsetMin = new Vector2(50f, -150f);
                rt.offsetMax = new Vector2(-50f, -50f);
            }
        }

        if (winTitleText != null)
        {
            winTitleText.fontSize = 34;
            winTitleText.alignment = TextAlignmentOptions.Center;
            winTitleText.textWrappingMode = TextWrappingModes.Normal;
            winTitleText.raycastTarget = false;

            RectTransform rt = winTitleText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, 125f);
                rt.sizeDelta = new Vector2(760f, 80f);
            }
        }

        if (winSubText != null)
        {
            winSubText.fontSize = 22;
            winSubText.alignment = TextAlignmentOptions.Center;
            winSubText.textWrappingMode = TextWrappingModes.NoWrap;
            winSubText.raycastTarget = false;

            RectTransform rt = winSubText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, 55f);
                rt.sizeDelta = new Vector2(560f, 45f);
            }
        }

        if (nextLevelButton != null)
        {
            RectTransform rt = nextLevelButton.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -35f);
                rt.sizeDelta = new Vector2(220f, 55f);
            }
        }

        if (gameOverText != null)
        {
            gameOverText.fontSize = 36;
            gameOverText.alignment = TextAlignmentOptions.Center;
            gameOverText.textWrappingMode = TextWrappingModes.Normal;
            gameOverText.raycastTarget = false;

            RectTransform rt = gameOverText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, 70f);
                rt.sizeDelta = new Vector2(720f, 80f);
            }
        }

        if (restartButton != null)
        {
            RectTransform rt = restartButton.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -25f);
                rt.sizeDelta = new Vector2(220f, 55f);
            }
        }
    }

    void Update()
    {
        if (!levelCompleted && !isGameOver)
        {
            if (UsesLevel3Features)
                UpdateTimer();

            if (keyObject != null && keyObject.activeInHierarchy)
                keyObject.transform.Rotate(0f, 90f * Time.deltaTime, 0f);

            if (levelKeys != null)
            {
                for (int i = 0; i < levelKeys.Length; i++)
                {
                    if (levelKeys[i] != null && levelKeys[i].activeInHierarchy)
                        levelKeys[i].transform.Rotate(0f, 90f * Time.deltaTime, 0f);
                }
            }
        }

        if (levelCompleted || isGameOver)
        {
            FreezePlayer();
        }
        else if (nearDoor && !doorOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoorAndCompleteLevel();
        }

        if (doorOpened && doorObject != null)
        {
            doorObject.position = Vector3.Lerp(
                doorObject.position,
                doorTargetPosition,
                Time.deltaTime * doorOpenSpeed
            );
        }
    }

    private void UpdateTimer()
    {
        if (!UsesLevel3Features) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            TriggerGameOver("GAME OVER - Time Up!");
            return;
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        if (!UsesLevel3Features)
        {
            timerText.gameObject.SetActive(false);
            return;
        }

        timerText.gameObject.SetActive(true);
        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
        timerText.color = totalSeconds <= 30 ? Color.red : Color.white;
    }

    private void UpdateChancesUI()
    {
        if (chancesText == null) return;

        if (!UsesLevel3Features)
        {
            chancesText.gameObject.SetActive(false);
            return;
        }

        chancesText.gameObject.SetActive(true);
        int clamped = Mathf.Clamp(remainingChances, 0, maxLaserChances);
        string hearts = "";

        for (int i = 0; i < maxLaserChances; i++)
        {
            hearts += (i < clamped) ? "♥️ " : "X";
        }

        chancesText.text = $"Chances: {hearts.TrimEnd()}";
        chancesText.color = clamped > 1 ? Color.red : new Color(1f, 0.35f, 0.1f);
    }

    
    public void TriggerInstantGameOver()
    {
        if (levelCompleted || isGameOver) return;
        TriggerGameOver("GAME OVER - Caught by Enemy!");
    }

    public void TriggerLaserGameOver()
    {
        HandleLaserHit(null);
    }

    public void HandleLaserHit(Collider laserCollider)
    {
        if (levelCompleted || isGameOver) return;
        if (Time.time - lastLaserHitTime < laserHitCooldown) return;

        lastLaserHitTime = Time.time;
        PlaySound(laserHitClip);

        if (UsesLevel3Features)
        {
            remainingChances = Mathf.Max(0, remainingChances - 1);
            UpdateChancesUI();

            if (remainingChances <= 0)
            {
                TriggerGameOver("GAME OVER - No Chances Left!");
            }
            else
            {
                SetPrompt($"Hit by Laser! Chances left: {remainingChances}", new Color(1f, 0.45f, 0.1f));
            }
            return;
        }

        TriggerGameOver("GAME OVER - Hit by Laser!");
    }

    private void TriggerGameOver(string message)
    {
        if (isGameOver || levelCompleted) return;

        isGameOver = true;
        nearDoor = false;
        FreezePlayer();
        PlaySound(gameOverClip);

        if (promptText != null)
            promptText.gameObject.SetActive(false);

        if (gameOverPanel != null)
        {
            gameOverPanel.transform.SetAsLastSibling();
            gameOverPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
            restartButton.interactable = true;
        }

        if (gameOverText != null)
        {
            gameOverText.text = message;
            gameOverText.color = new Color(1f, 0.3f, 0.3f);
        }
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        CancelInvoke();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private bool IsLaserCollider(Collider other)
    {
        string objName = other.gameObject.name.ToLower();
        string tagName = "";
        try { tagName = other.tag.ToLower(); } catch { }

        return tagName == "laser" || objName.Contains("laser") || other.GetComponentInParent<LaserHazard>() != null;
    }

    private void FreezePlayer()
    {
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    private GameObject GetMatchedKeyObject(Collider other)
    {
        if (keyObject != null && (other.gameObject == keyObject || other.transform.IsChildOf(keyObject.transform)))
            return keyObject;

        if (levelKeys != null)
        {
            for (int i = 0; i < levelKeys.Length; i++)
            {
                if (levelKeys[i] != null && (other.gameObject == levelKeys[i] || other.transform.IsChildOf(levelKeys[i].transform)))
                    return levelKeys[i];
            }
        }

        string objName = other.gameObject.name.ToLower();
        string tagName = "";
        try { tagName = other.tag.ToLower(); } catch { }

        if (tagName == "key" || objName.Contains("key"))
            return other.gameObject;

        return null;
    }

    private bool IsDoorTriggerObject(Collider other)
    {
        string objName = other.gameObject.name.ToLower();
        return objName.Contains("doortrigger") || (doorObject != null && other.transform.IsChildOf(doorObject) && objName.Contains("trigger"));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelCompleted || isGameOver) return;

        if (IsLaserCollider(other))
        {
            HandleLaserHit(other);
            return;
        }

        GameObject hitKey = GetMatchedKeyObject(other);
        if (hitKey != null && hitKey.activeInHierarchy)
        {
            hitKey.SetActive(false);
            collectedKeys = Mathf.Min(collectedKeys + 1, totalKeysInLevel);
            UpdateKeysUI();
            PlaySound(keyPickupClip);

            if (collectedKeys >= totalKeysInLevel)
            {
                PlaySound(doorUnlockClip);
                if (door3DText != null)
                {
                    door3DText.text = "EXIT DOOR\nUNLOCKED";
                    door3DText.color = Color.green;
                }
                SetPrompt("All Keys Collected (" + collectedKeys + "/" + totalKeysInLevel + ") — Go to the exit door and press E!", Color.green);
            }
            else
            {
                int left = totalKeysInLevel - collectedKeys;
                SetPrompt("Key Collected (" + collectedKeys + "/" + totalKeysInLevel + ") — Find " + left + " more key(s).", Color.cyan);
            }
            return;
        }

        if (IsDoorTriggerObject(other))
        {
            nearDoor = true;
            if (!doorOpened)
            {
                if (collectedKeys >= totalKeysInLevel)
                    SetPrompt("Press E to open the door (" + collectedKeys + "/" + totalKeysInLevel + " Keys)", Color.green);
                else
                    SetPrompt("Door Locked (" + collectedKeys + "/" + totalKeysInLevel + " Keys) — Collect all " + totalKeysInLevel + " keys first.", Color.red);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsDoorTriggerObject(other))
        {
            nearDoor = false;
            if (!doorOpened && !levelCompleted && !isGameOver)
            {
                if (collectedKeys >= totalKeysInLevel)
                    SetPrompt("All Keys Collected (" + collectedKeys + "/" + totalKeysInLevel + ") — Proceed to the exit door.", Color.cyan);
                else
                    SetPrompt("Level " + currentLevel + "/" + totalLevels + " — Keys: " + collectedKeys + "/" + totalKeysInLevel + " | Find remaining keys.", Color.white);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (levelCompleted || isGameOver) return;

        if (IsLaserCollider(collision.collider))
        {
            HandleLaserHit(collision.collider);
        }
    }

    private void SetPrompt(string message, Color color)
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.text = message;
            promptText.color = color;
        }
    }

    void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = "Level " + currentLevel + "/" + totalLevels;
            levelText.color = Color.yellow;
            levelText.gameObject.SetActive(true);

            if (levelTextRoutine != null)
                StopCoroutine(levelTextRoutine);

            levelTextRoutine = StartCoroutine(HideLevelTextAfterDelay(levelTextDuration));
        }
    }

    private IEnumerator HideLevelTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (levelText != null)
        {
            levelText.gameObject.SetActive(false);
        }
        levelTextRoutine = null;
    }

    void UpdateKeysUI()
    {
        if (keysText != null)
        {
            keysText.gameObject.SetActive(true);
            int remainingKeys = Mathf.Max(0, totalKeysInLevel - collectedKeys);
            keysText.text = "Keys: " + collectedKeys + "/" + totalKeysInLevel + " (Left: " + remainingKeys + ")";
            keysText.color = collectedKeys >= totalKeysInLevel ? Color.green : Color.yellow;
        }
    }

    void SetInitialDoorAndPrompt()
    {
        if (door3DText != null)
        {
            door3DText.text = "EXIT DOOR\nLOCKED";
            door3DText.color = Color.red;
        }

        SetPrompt("Level " + currentLevel + "/" + totalLevels + " — Keys: " + collectedKeys + "/" + totalKeysInLevel + " | Find " + totalKeysInLevel + " key(s) to unlock exit.", Color.white);
    }

    private void ApplyWinTextsForCurrentLevel()
    {
        bool hasNextLevel = (activeSceneName == "level1" || activeSceneName == "Level2" || currentLevel < totalLevels);

        if (winTitleText != null)
        {
            winTitleText.gameObject.SetActive(true);
            winTitleText.text = "YOU ESCAPE - GAME WIN!";
            winTitleText.color = new Color(1f, 0.84f, 0f);
        }

        if (hasNextLevel)
        {
            string nextNum = (activeSceneName == "level1" || currentLevel == 1) ? "Level 2" : "Level 3";

            if (winSubText != null)
            {
                winSubText.gameObject.SetActive(true);
                winSubText.text = $"Unlocked: {nextNum}";
                winSubText.color = Color.white;
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.SetActive(true);
                Button nlBtn = nextLevelButton.GetComponent<Button>();
                if (nlBtn != null) nlBtn.interactable = true;
            }
        }
        else
        {
            if (winSubText != null)
            {
                winSubText.gameObject.SetActive(true);
                winSubText.text = "3/3 Level Complete";
                winSubText.color = Color.white;
            }

            if (nextLevelButton != null)
                nextLevelButton.SetActive(false);
        }
    }

    void OpenDoorAndCompleteLevel()
    {
        levelCompleted = true;
        nearDoor = false;
        doorOpened = true;
        doorTargetPosition = doorClosedPosition + doorOpenOffset;

        FreezePlayer();
        PlaySound(doorOpenClip);
        PlaySound(winClip);

        if (promptText != null)
            promptText.gameObject.SetActive(false);

        if (door3DText != null)
            door3DText.gameObject.SetActive(false);

        ApplyWinTextsForCurrentLevel();

        if (levelCompletePanel != null)
        {
            levelCompletePanel.transform.SetAsLastSibling();
            levelCompletePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (autoLoadNextLevel && (activeSceneName == "level1" || activeSceneName == "Level2" || currentLevel < totalLevels))
        {
            Invoke(nameof(LoadNextLevel), nextLevelDelay);
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        CancelInvoke(nameof(LoadNextLevel));

        string targetScene = nextLevelSceneName;
        if (string.IsNullOrEmpty(targetScene))
        {
            if (activeSceneName == "level1" || currentLevel == 1) targetScene = "Level2";
            else if (activeSceneName == "Level2" || currentLevel == 2) targetScene = "Level3";
        }

        if (!string.IsNullOrEmpty(targetScene) && Application.CanStreamedLevelBeLoaded(targetScene))
        {
            SceneManager.LoadScene(targetScene);
            return;
        }

        int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextBuildIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextBuildIndex);
        }
    }
}