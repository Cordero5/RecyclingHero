using UnityEngine;
using UnityEngine.UI;

namespace RecyclingHero
{
    /// <summary>
    /// All HUD, toast, pause and end-screen UI. Built by the editor scene builder
    /// with references pre-wired; this script only updates and shows/hides panels.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HUD")]
        public Text scoreText;
        public Text timeText;
        public Text wasteText;
        public Text carryText;
        public GameObject hudPanel;

        [Header("Toast")]
        public Text toastText;
        public GameObject toastPanel;
        private float toastTimer;

        [Header("Pause")]
        public GameObject pausePanel;
        public Button resumeButton;
        public Button quitButton;

        [Header("End")]
        public GameObject endPanel;
        public Text endTitle;
        public Text endStats;
        public Button restartButton;
        public Button endQuitButton;

        private void Start()
        {
            ShowHUD();
            HideToast();
        }

        private void Update()
        {
            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f) HideToast();
            }
        }

        public void ShowHUD()
        {
            if (hudPanel != null) hudPanel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (endPanel != null) endPanel.SetActive(false);
        }

        public void UpdateHUD(int score, float timeLeft, int collected, int total, bool carrying)
        {
            if (scoreText != null) scoreText.text = "Score: " + score;
            if (timeText != null)
            {
                int s = Mathf.Max(0, Mathf.CeilToInt(timeLeft));
                timeText.text = $"Time: {s / 60:00}:{s % 60:00}";
            }
            if (wasteText != null) wasteText.text = $"Waste: {collected}/{total}";
            if (carryText != null) carryText.text = carrying ? "Press E to drop" : "Press E to pick up";
        }

        public void ShowToast(string message)
        {
            if (toastPanel == null || toastText == null) return;
            toastPanel.SetActive(true);
            toastText.text = message;
            toastTimer = 1.5f;
        }

        private void HideToast()
        {
            if (toastPanel != null) toastPanel.SetActive(false);
        }

        public void ShowEndScreen(bool won, int score, int collected, int total)
        {
            if (endPanel == null) return;
            endPanel.SetActive(true);
            if (endTitle != null)
            {
                endTitle.text = won ? "You Win!" : "Time's Up!";
                endTitle.color = won ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.9f, 0.4f, 0.3f);
            }
            if (endStats != null)
                endStats.text = $"Score: {score}\nWaste recycled: {collected}/{total}";
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void ShowPause()
        {
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void HidePause()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }
}

