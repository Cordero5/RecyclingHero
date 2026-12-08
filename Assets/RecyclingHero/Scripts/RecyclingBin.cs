using UnityEngine;

namespace RecyclingHero
{
    /// <summary>A bin that accepts exactly one waste type. Flashes red on a wrong drop.</summary>
    public class RecyclingBin : MonoBehaviour
    {
        public WasteType acceptedType;

        private Renderer[] renderers;
        private Color[] baseColors;
        private float flashTimer = 0f;
        private float flashDuration = 0.4f;

        private void Start()
        {
            renderers = GetComponentsInChildren<Renderer>();
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                baseColors[i] = renderers[i].material.color;
        }

        public bool TryAccept(WasteType type)
        {
            return type == acceptedType;
        }

        public void FlashWrong()
        {
            flashTimer = flashDuration;
            foreach (var r in renderers)
                r.material.color = new Color(1f, 0.2f, 0.2f);
        }

        private void Update()
        {
            if (flashTimer <= 0f) return;
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].material.color = baseColors[i];
            }
        }
    }
}
