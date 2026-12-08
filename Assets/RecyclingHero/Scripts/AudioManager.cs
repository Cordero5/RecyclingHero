using UnityEngine;

namespace RecyclingHero
{
    /// <summary>
    /// Plays procedural sound effects so the game works without any audio assets.
    /// Creates its own AudioSource at runtime.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource source;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        public void Play(string clipName)
        {
            if (source == null) return;
            switch (clipName)
            {
                case "Pickup":
                    PlayTone(520f, 0.08f, 0.5f);
                    break;
                case "Drop":
                    PlayTone(220f, 0.1f, 0.4f);
                    break;
                case "Correct":
                    PlayTone(660f, 0.12f, 0.6f);
                    PlayTone(880f, 0.12f, 0.5f, 0.10f);
                    break;
                case "Wrong":
                    PlayTone(180f, 0.25f, 0.6f);
                    break;
                case "Win":
                    PlayTone(523f, 0.15f, 0.6f);
                    PlayTone(659f, 0.15f, 0.6f, 0.15f);
                    PlayTone(784f, 0.3f, 0.6f, 0.30f);
                    break;
                case "Lose":
                    PlayTone(200f, 0.4f, 0.6f);
                    break;
            }
        }

        private void PlayTone(float freq, float duration, float volume, float delay = 0f)
        {
            if (delay > 0f)
            {
                StartCoroutine(PlayToneDelayed(freq, duration, volume, delay));
                return;
            }
            int sampleRate = 44100;
            int samples = (int)(sampleRate * duration);
            var clip = AudioClip.Create("tone", samples, 1, sampleRate, false);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * volume;
            }
            clip.SetData(data, 0);
            source.PlayOneShot(clip);
        }

        private System.Collections.IEnumerator PlayToneDelayed(float freq, float duration, float volume, float delay)
        {
            yield return new WaitForSeconds(delay);
            PlayTone(freq, duration, volume);
        }
    }
}
