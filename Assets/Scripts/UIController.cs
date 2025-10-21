using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [Header("Player HP")]
    public TMP_Text HPDisplay;
    [SerializeField] Slider hpSlider;
    [SerializeField] Image hpFill;
    [SerializeField] Gradient hpGradient;
    [SerializeField] bool smoothBar = true;
    [SerializeField, Range(3f, 30f)] float barLerpSpeed = 12f;
    public Image healthBar;
    public float health = 30;
    public float maxhealth;

    [Header("Wave / UI")]
    public TMP_Text MonCount;
    private int remaining = 5;
    public RectTransform progress;
    public GameObject Tower;
    public GameObject Platform;
    private ElevatorLogic Elevator;
    public GameObject GameOverPanel;
    public Transform player;
    public TakeDamageScript damageEffect;

    [Header("I-frames")]
    public float invincibilityDuration = 1f;

    [Header("Hit Effect (URP)")]
    [SerializeField] HitEffectURP hitFX;

    // --------- BANNERS ----------
    [Header("Wave Banners")]
    [Tooltip("Full-screen UI Image that will display the banners. Should be on your HUD Canvas.")]
    [SerializeField] Image bannerImage;              // assign a full-screen Image (Raycast Target off)
    [SerializeField] CanvasGroup bannerGroup;        // add a CanvasGroup to the same object

    [Tooltip("Shown for ~5s on game start.")]
    [SerializeField] Sprite welcomeSprite;

    [Tooltip("Shown at the start of each wave (index = wave-1).")]
    [SerializeField] List<Sprite> waveStartSprites = new List<Sprite>();

    [Tooltip("Shown when a wave is cleared (index = wave-1).")]
    [SerializeField] List<Sprite> wavePassedSprites = new List<Sprite>();

    [SerializeField] float fadeTime = 0.35f;
    [SerializeField] float startHoldTime = 2.0f;
    [SerializeField] float passedHoldTime = 1.5f;
    [SerializeField] float welcomeHoldTime = 5.0f;

    int currentWave = 1;
    bool showingBanner = false;
    // ----------------------------

    // internals
    private float towerHeight;
    private bool isInvincible = false;
    private float hpSliderTarget;

    void Awake()
    {
        Time.timeScale = 1f;
        if (!hitFX) hitFX = FindAnyObjectByType<HitEffectURP>(FindObjectsInactive.Include);
    }

    void Start()
    {
        Elevator = Platform.GetComponent<ElevatorLogic>();

        if (Tower != null)
            towerHeight = Tower.GetComponent<Renderer>().bounds.size.y * 3;

        if (GameOverPanel != null)
            GameOverPanel.SetActive(false);

        maxhealth = health;
        if (HPDisplay) HPDisplay.text = health.ToString();

        if (hpSlider)
        {
            hpSlider.wholeNumbers = true;
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxhealth;
            hpSlider.value = health;
            hpSlider.Rebuild(CanvasUpdate.LatePreRender);
        }
        UpdateHpFillColor();

        if (MonCount) MonCount.text = "0";

        // Hide banner initially
        if (bannerGroup)
        {
            bannerGroup.alpha = 0f;
            bannerImage.enabled = false;
        }

        // Welcome message
        if (welcomeSprite) StartCoroutine(ShowBanner(welcomeSprite, welcomeHoldTime));
    }

    void Update()
    {
        if (healthBar)
            healthBar.fillAmount = Mathf.Clamp(health / maxhealth, 0, 1);

        if (HPDisplay) HPDisplay.text = health.ToString();

        if (hpSlider)
        {
            hpSlider.wholeNumbers = true;
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxhealth;
            hpSlider.value = health;
            hpSlider.Rebuild(CanvasUpdate.LatePreRender);
        }
        UpdateHpFillColor();

        if (smoothBar && hpSlider)
        {
            if (!Mathf.Approximately(hpSlider.value, hpSliderTarget))
            {
                hpSlider.value = Mathf.MoveTowards(hpSlider.value, hpSliderTarget, barLerpSpeed * Time.unscaledDeltaTime);
                UpdateHpFillColor();
            }
        }

        if (player != null && Tower != null && progress)
        {
            float progressPercent = Mathf.Clamp01(player.position.y / Mathf.Max(0.0001f, towerHeight));
            progress.sizeDelta = new Vector2(60, 400 * progressPercent);
        }

        if (player && player.position.y < 0f)
        {
            TriggerGameOver();
        }
    }

    // ---------- HP ----------
    public void onHit() => ApplyDamage(1);

    public void ApplyDamage(int amount)
    {
        if (isInvincible || health <= 0) return;

        health = Mathf.Max(0, health - Mathf.Abs(amount));
        if (HPDisplay) HPDisplay.text = health.ToString();

        if (hpSlider)
        {
            hpSliderTarget = health;
            if (!smoothBar) { hpSlider.value = hpSliderTarget; UpdateHpFillColor(); }
        }

        hitFX?.Pulse();

        if (damageEffect != null) StartCoroutine(damageEffect.TakeDamageEffect());

        if (health <= 0) TriggerGameOver();
        else StartCoroutine(InvincibilityWindow());
    }

    void UpdateHpFillColor()
    {
        if (hpFill && hpGradient.colorKeys.Length > 0 && hpSlider && hpSlider.maxValue > 0.001f)
        {
            float t = hpSlider.value / hpSlider.maxValue;
            hpFill.color = hpGradient.Evaluate(t);
        }
    }

    // ---------- Game Flow ----------
    void TriggerGameOver()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SplashFade fade = FindObjectOfType<SplashFade>();
        if (fade != null)
        {
            fade.OnPlayerDeath();
        }
        else
        {
            if (GameOverPanel != null)
                GameOverPanel.SetActive(true);
        }
    }


    IEnumerator InvincibilityWindow()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    // Called by ElevatorLogic via SendMessage("startWave", monCount)
    public void startWave(int count)
    {
        remaining = count;
        if (MonCount) MonCount.text = count.ToString();

        // Show "Wave X Starting" banner
        Sprite s = GetIndexed(waveStartSprites, currentWave - 1);
        if (s) StartCoroutine(ShowBanner(s, startHoldTime));
    }

    public void Kill()
    {
        remaining -= 1;
        if (MonCount) MonCount.text = remaining.ToString();
        if (remaining <= 0)
        {
            // Wave cleared → show "passed" banner, then advance
            StartCoroutine(HandleWaveClearedThenAdvance());
        }
    }

    IEnumerator HandleWaveClearedThenAdvance()
    {
        Sprite s = GetIndexed(wavePassedSprites, currentWave - 1);
        if (s) yield return ShowBanner(s, passedHoldTime);

        currentWave += 1;              // move to next wave index for future banners
        Elevator.Advance = true;       // triggers elevator to move and next wave to begin
    }

    // ---------- Banner helpers ----------
    IEnumerator ShowBanner(Sprite sprite, float hold)
    {
        if (!bannerImage || !bannerGroup || sprite == null) yield break;

        showingBanner = true;
        bannerImage.sprite = sprite;
        bannerImage.enabled = true;

        // fade in
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            bannerGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
            yield return null;
        }
        bannerGroup.alpha = 1f;

        // hold
        yield return new WaitForSecondsRealtime(hold);

        // fade out
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            bannerGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            yield return null;
        }
        bannerGroup.alpha = 0f;
        bannerImage.enabled = false;
        showingBanner = false;
    }

    Sprite GetIndexed(List<Sprite> list, int index)
    {
        if (list == null || list.Count == 0) return null;
        if (index < 0 || index >= list.Count) return null;
        return list[index];
    }

    // ---------- Menu ----------
    public void RestartGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Main Menu");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}