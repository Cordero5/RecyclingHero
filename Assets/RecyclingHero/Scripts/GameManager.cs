using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RecyclingHero
{
    /// <summary>
    /// Core game loop for Recycling Hero: score, timer, carry/drop logic,
    /// win and game-over conditions. Scans for WasteItem and RecyclingBin
    /// objects automatically so no Inspector wiring is required.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Refs (auto-found if empty)")]
        public PlayerController player;
        public UIManager ui;

        [Header("Settings")]
        public float gameDuration = 180f;   // 3 minutes
        public float pickupRange = 3f;
        public float dropRange = 3.5f;
        public float carryLift = 1.6f;

        public int score { get; private set; }
        public int totalWaste { get; private set; }
        public int collected { get; private set; }
        public float timeRemaining { get; private set; }
        public bool isGameOver { get; private set; }
        public bool isPaused { get; private set; }

        private WasteItem carried;
        private RecyclingBin[] bins;

        private void Start()
        {
            if (player == null) player = FindObjectOfType<PlayerController>();
            if (ui == null) ui = FindObjectOfType<UIManager>();

            bins = FindObjectsOfType<RecyclingBin>();
            WasteItem[] all = FindObjectsOfType<WasteItem>();
            totalWaste = all.Length;
            timeRemaining = gameDuration;
            isGameOver = false;
            isPaused = false;

            SetPaused(false);
            if (ui != null) ui.ShowHUD();
        }

        private void Update()
        {
            if (isGameOver) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SetPaused(!isPaused);
                return;
            }
            if (isPaused) return;

            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                EndGame(collected >= totalWaste);
                return;
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (carried != null) TryDrop();
                else TryPickup();
            }

            if (ui != null) ui.UpdateHUD(score, timeRemaining, collected, totalWaste, carried != null);
        }

        private void TryPickup()
        {
            WasteItem nearest = null;
            float best = pickupRange;
            foreach (var w in FindObjectsOfType<WasteItem>())
            {
                if (w.isCarried) continue;
                float d = Vector3.Distance(transform.position, w.transform.position);
                if (d <= best)
                {
                    best = d;
                    nearest = w;
                }
            }

            if (nearest == null) return;

            carried = nearest;
            nearest.isCarried = true;
            nearest.transform.SetParent(transform);
            nearest.transform.localPosition = new Vector3(0.7f, carryLift, 0.3f);
            nearest.transform.localRotation = Quaternion.identity;
            AudioManager.Instance.Play("Pickup");
        }

        private void TryDrop()
        {
            if (carried == null) return;

            RecyclingBin nearestBin = null;
            float best = dropRange;
            foreach (var b in bins)
            {
                if (b == null) continue;
                float d = Vector3.Distance(transform.position, b.transform.position);
                if (d <= best)
                {
                    best = d;
                    nearestBin = b;
                }
            }

            if (nearestBin != null)
            {
                if (nearestBin.TryAccept(carried.type))
                {
                    collected++;
                    score += 100;
                    Destroy(carried.gameObject);
                    carried = null;
                    AudioManager.Instance.Play("Correct");
                    if (ui != null) ui.ShowToast($"Correct! +100 ({nearestBin.acceptedType})");
                    if (collected >= totalWaste) EndGame(true);
                    return;
                }
                else
                {
                    nearestBin.FlashWrong();
                    score = Mathf.Max(0, score - 25);
                    AudioManager.Instance.Play("Wrong");
                    if (ui != null) ui.ShowToast("Wrong bin! -25");
                }
            }

            // Drop at player's feet
            carried.transform.SetParent(null);
            carried.transform.position = transform.position + transform.forward * 1.5f + Vector3.up * 0.2f;
            carried.transform.rotation = Quaternion.identity;
            carried.isCarried = false;
            carried.ResetBobBase();
            carried = null;
            AudioManager.Instance.Play("Drop");
        }

        private void EndGame(bool won)
        {
            isGameOver = true;
            SetPaused(true);
            if (ui != null) ui.ShowEndScreen(won, score, collected, totalWaste);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitToMenu()
        {
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded("MainMenu"))
                SceneManager.LoadScene("MainMenu");
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (player != null) player.SetPaused(paused);
        }
    }
}
