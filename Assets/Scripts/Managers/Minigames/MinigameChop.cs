using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MinigameQTE : Minigame
{
    // ── Inspector ────────────────────────────────────────────────────────
    [Header("Timing")]
    [SerializeField] private float firstWindowDuration = 2.0f;
    [SerializeField] private float speedMultiplier = 0.6f;   // each round = previous * this

    [Header("UI References")]
    [SerializeField] private ProgressBar timerBar;       // same ProgressBar used elsewhere in project
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text roundText;      // "Round 1 / 3"
    [SerializeField] private TMP_Text resultText;     // "SUCCESS!" / "FAIL!"
    [SerializeField] private TMP_Text buttonLabel;

    // ── State ────────────────────────────────────────────────────────────
    private int round;
    private float windowDuration;
    private float timer;
    private bool waitingForInput;

    private const int TOTAL_ROUNDS = 3;

    // ── Minigame lifecycle ───────────────────────────────────────────────
    public override void StartMinigame(uint valueUint = 0, MinigameManager minigameManager = null)
    {
        base.StartMinigame(valueUint, minigameManager);

        // Wire the on-screen button to the interact action
        actionButton.onClick.AddListener(OnButtonPressed);
        manager.SetInteract(OnButtonPressed);

        resultText.gameObject.SetActive(false);
        round = 0;
        windowDuration = firstWindowDuration;
        BeginRound();
    }

    public override void EndMinigame()
    {
        base.EndMinigame();
        actionButton.onClick.RemoveListener(OnButtonPressed);
    }

    // ── Update (via UpdateManager / IMyUpdate) ───────────────────────────
    protected override void OnUpdate()
    {
        if (!waitingForInput) return;

        timer -= Time.deltaTime;
        timerBar.SetFillAmount(timer / windowDuration);   // ProgressBar API matches the project

        UpdateBarColor(timer / windowDuration);

        if (timer <= 0f)
            HandleMiss();
    }

    // ── Round logic ──────────────────────────────────────────────────────
    private void BeginRound()
    {
        timer = windowDuration;
        waitingForInput = true;

        roundText.text = $"Round {round + 1} / {TOTAL_ROUNDS}";
        buttonLabel.text = LabelForRound(round + 1);
        actionButton.interactable = true;

        timerBar.SetFillAmount(1f);
    }

    private void OnButtonPressed()
    {
        if (!waitingForInput) return;

        HandleHit();
    }

    private void HandleHit()
    {
        waitingForInput = false;
        round++;

        if (round >= TOTAL_ROUNDS)
        {
            StartCoroutine(FinishSequence(true));
        }
        else
        {
            windowDuration *= speedMultiplier;
            StartCoroutine(HitFlashThenNextRound());
        }
    }

    private void HandleMiss()
    {
        waitingForInput = false;
        StartCoroutine(FinishSequence(false));
    }

    // ── Coroutines ───────────────────────────────────────────────────────
    private IEnumerator HitFlashThenNextRound()
    {
        actionButton.interactable = false;
        timerBar.SetFillAmount(1f);
        yield return new WaitForSeconds(0.25f);
        BeginRound();
    }

    private IEnumerator FinishSequence(bool success)
    {
        actionButton.interactable = false;
        resultText.gameObject.SetActive(true);
        resultText.text = success ? "SUCCESS!" : "FAIL!";
        resultText.color = success ? Color.green : Color.red;

        yield return new WaitForSeconds(1.0f);

        // Positive value = success, negative = fail  (matches project convention)
        manager.EndMinigame(success ? 1f : -1f);
    }

    // ── Helpers ──────────────────────────────────────────────────────────
    private void UpdateBarColor(float t)
    {
        // You can swap these for your project's color palette
        if (t > 0.5f) timerBar.GetComponent<Image>().color = Color.green;
        else if (t > 0.25f) timerBar.GetComponent<Image>().color = Color.yellow;
        else timerBar.GetComponent<Image>().color = Color.red;
    }

    private static string LabelForRound(int r) => r switch
    {
        1 => "PRESS!",
        2 => "AGAIN!",
        3 => "NOW!",
        _ => "GO!"
    };
}