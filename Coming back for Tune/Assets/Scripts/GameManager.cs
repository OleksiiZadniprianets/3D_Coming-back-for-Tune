using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Music")]
    public AudioSource music;

    [Header("Player")]
    public PlayerMovement player;

    [Header("Spawner")]
    public ObstacleSpawner spawner;

    [Header("UI")]
    public GameObject losePanel;
    public TMP_Text timeText;
    public TMP_Text finalTimeText;
    public TMP_Text historyText;

    [Header("Health")]
    public int maxHP = 2;
    private int currentHP;

    private bool gameOver = false;
    private float survivalTime = 0f;

    private bool isDestroyMode = false;
    private Obstacle hoveredObstacle;

    public float destroyCooldown = 1f;
    private float destroyTimer = 0f;
    public float destroyRange = 15f;

    public float controlCooldown = 1f;
    private float controlTimer = 0f;

    public float forceCooldown = 3f;
    private float forceTimer = 0f;
    public float forceRange = 10f;
    public float forcePower = 8f;

    public float slowCooldown = 8f;
    private float slowTimer = 0f;


    public Image destroyCooldownImage;
    public Image controlCooldownImage;
    public Image forceCooldownImage;
    public Image slowCooldownImage;

    private static List<float> lastRuns = new List<float>();

    void Start()
    {
        currentHP = maxHP;
        losePanel.SetActive(false);

        if (music != null)
            music.Play();
        if (historyText != null);
        UpdateHistoryUI();
    }

    void Update()
    {
        if (gameOver) return;

        survivalTime += Time.deltaTime;
        if (timeText != null)
            timeText.text = "Time: " + survivalTime.ToString("F1") + "s";

        destroyTimer = Mathf.Max(0, destroyTimer - Time.deltaTime);
        controlTimer = Mathf.Max(0, controlTimer - Time.deltaTime);
        forceTimer = Mathf.Max(0, forceTimer - Time.deltaTime);
        slowTimer = Mathf.Max(0, slowTimer - Time.deltaTime);

        if (destroyCooldownImage != null)
            destroyCooldownImage.fillAmount = destroyTimer / destroyCooldown;

        if (controlCooldownImage != null)
            controlCooldownImage.fillAmount = controlTimer / controlCooldown;

        if (forceCooldownImage != null)
            forceCooldownImage.fillAmount = forceTimer / forceCooldown;

        if (slowCooldownImage != null)
            slowCooldownImage.fillAmount = slowTimer / slowCooldown;

        HandleHover();

        if (isDestroyMode && Input.GetMouseButtonDown(0))
        {
            TryDestroyObstacle();
        }
    }

    void HandleHover()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        Obstacle newHovered = null;

        if (Physics.Raycast(ray, out hit))
        {
            newHovered = hit.collider.GetComponent<Obstacle>();
        }

        if (hoveredObstacle != newHovered)
        {
            if (hoveredObstacle != null)
                hoveredObstacle.SetHighlight(false);

            hoveredObstacle = newHovered;

            if (hoveredObstacle != null)
                hoveredObstacle.SetHighlight(true);
        }

        if (newHovered == null && hoveredObstacle != null)
        {
            hoveredObstacle.SetHighlight(false);
            hoveredObstacle = null;
        }
    }

    void TryDestroyObstacle()
    {
        if (hoveredObstacle == null) return;

        float dist = Vector3.Distance(player.transform.position, hoveredObstacle.transform.position);
        if (dist > destroyRange) return;

        hoveredObstacle.DestroyObstacle();
        isDestroyMode = false;
    }

    public void PressDestroy()
    {
        if (gameOver || destroyTimer > 0) return;

        isDestroyMode = true;
        destroyTimer = destroyCooldown;
    }

    public void PressControl()
    {
        if (gameOver || controlTimer > 0) return;

        player.EnableControl(3f);
        controlTimer = controlCooldown;
    }

    public void PressForce()
    {
        if (gameOver || forceTimer > 0) return;

        ForceObstacles();
        forceTimer = forceCooldown;
    }

    void ForceObstacles()
    {
        Collider[] hits = Physics.OverlapSphere(player.transform.position, forceRange);

        foreach (Collider hit in hits)
        {
            Obstacle obstacle = hit.GetComponent<Obstacle>();

            if (obstacle != null &&
               (obstacle.type == Obstacle.ObstacleType.Destroyable ||
                obstacle.type == Obstacle.ObstacleType.Moving))
            {
                Rigidbody rb = obstacle.GetComponent<Rigidbody>();

                if (rb == null)
                    rb = obstacle.gameObject.AddComponent<Rigidbody>();

                rb.useGravity = true;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

                Vector3 dir = Vector3.up * 2f + Vector3.forward;

                rb.AddForce(dir.normalized * forcePower * 2.25f, ForceMode.Impulse);
            }
        }
    }

    public void PressSlow()
    {
        if (gameOver || slowTimer > 0) return;

        StartCoroutine(SlowTime());
        slowTimer = slowCooldown;
    }

    System.Collections.IEnumerator SlowTime()
    {
        Time.timeScale = 0.5f;

        if (music != null)
            music.pitch = 0.7f; // 🔥 сповільнюємо звук

        yield return new WaitForSecondsRealtime(2.5f);

        Time.timeScale = 1f;

        if (music != null)
            music.pitch = 1f; // повертаємо назад
    }

    public void FailGame()
    {
        if (gameOver) return;

        currentHP--;

        if (currentHP <= 0)
            GameOver();
    }

    void GameOver()
    {
        gameOver = true;

        if (music != null)
            music.Stop();

        if (player != null)
            player.enabled = false;

        if (spawner != null)
            spawner.enabled = false;

        SaveRun(survivalTime);

        UpdateHistoryUI();

        losePanel.SetActive(true);

        if (finalTimeText != null)
            finalTimeText.text = "You survived: " + survivalTime.ToString("F1") + "s";
        if (historyText != null);
    }

    void SaveRun(float time)
    {
        lastRuns.Insert(0, time);

        if (lastRuns.Count > 3)
            lastRuns.RemoveAt(3);
    }

    void UpdateHistoryUI()
    {
        if (historyText == null) return;

        string text = "Last runs:\n";

        for (int i = 0; i < lastRuns.Count; i++)
        {
            text += lastRuns[i].ToString("F1") + "s\n";
        }

        historyText.text = text;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}