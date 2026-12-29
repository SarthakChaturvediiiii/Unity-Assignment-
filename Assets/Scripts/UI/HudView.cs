using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Only shows things and reports button clicks.
public class HudView : MonoBehaviour
{
    [SerializeField] private TMP_Text stepText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text mistakesText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private TMP_Text startLabel;
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private GameObject summaryPanel;
    [SerializeField] private GameObject errorPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button[] resetButtons;
    [SerializeField] private Color lockedColor = new(0.45f, 0.45f, 0.45f);
    [SerializeField] private Color unlockedColor = new(0.15f, 0.65f, 0.3f);
    [SerializeField] private float warningSeconds = 3f;

    public event Action StartClicked;
    public event Action ResetClicked;

    private Coroutine hideWarning;
    private int shownSecond = -1;

    private void Awake()
    {
        startButton.onClick.AddListener(() => StartClicked?.Invoke());
        foreach (Button button in resetButtons) button.onClick.AddListener(() => ResetClicked?.Invoke());
    }

    public void ShowStep(string text) => stepText.text = text;
    public void ShowMistakes(int count) => mistakesText.text = "Mistakes: " + count;

    // Builds a new string only when the shown second changes.
    public void ShowTime(float seconds)
    {
        if ((int)seconds == shownSecond) return;

        shownSecond = (int)seconds;
        timerText.text = FormatTime(seconds);
    }

    public void ShowWarning(string message)
    {
        if (hideWarning != null) StopCoroutine(hideWarning);
        warningText.text = message;
        if (!string.IsNullOrEmpty(message)) hideWarning = StartCoroutine(HideWarningLater());
    }

    // The locked button can still be clicked, so an early press is counted as a mistake.
    public void SetStartUnlocked(bool unlocked)
    {
        startButton.image.color = unlocked ? unlockedColor : lockedColor;
        startLabel.text = unlocked ? "Start Machine" : "Start Machine (locked)";
    }

    public void ShowSummary(string text)
    {
        summaryPanel.SetActive(text != null);
        summaryText.text = text ?? "";
    }

    public void ShowError(string text)
    {
        errorPanel.SetActive(text != null);
        errorText.text = text ?? "";
    }

    public static string FormatTime(float seconds) => $"{(int)seconds / 60:00}:{(int)seconds % 60:00}";

    private IEnumerator HideWarningLater()
    {
        yield return new WaitForSeconds(warningSeconds);
        warningText.text = "";
    }
}
