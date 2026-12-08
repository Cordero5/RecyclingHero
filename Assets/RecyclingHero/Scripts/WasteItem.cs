using UnityEngine;

namespace RecyclingHero
{
    /// <summary>A collectible piece of waste. Bobs and spins until picked up.</summary>
    public class WasteItem : MonoBehaviour
    {
        public WasteType type;
        public bool isCarried = false;

        private float baseY;
        private float phase;

        private void Start()
        {
            baseY = transform.position.y;
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            if (isCarried) return;

            Vector3 p = transform.position;
            p.y = baseY + Mathf.Sin(Time.time * 2f + phase) * 0.15f;
            transform.position = p;
            transform.Rotate(Vector3.up, 45f * Time.deltaTime, Space.World);
        }

        /// <summary>Re-anchor the bob after the item is dropped on the ground.</summary>
        public void ResetBobBase()
        {
            baseY = transform.position.y;
        }
    }
}
