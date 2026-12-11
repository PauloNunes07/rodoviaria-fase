using UnityEngine;

namespace Ermo
{
    // Drives the mall's neon pulse, the failing ballasts and the escalator treads.
    // Purely visual: no collider is ever touched here, so the player cannot fall
    // through a moving prop.
    public sealed class MallFlicker : MonoBehaviour
    {
        private ShoppingGeometry geometry;
        private Vector2[] scrollOffsets;
        private float timeOffset;

        public void Initialize(ShoppingGeometry source)
        {
            geometry = source;
            timeOffset = (source?.flickers.Count ?? 0) * .37f;
            if (geometry == null) return;
            scrollOffsets = new Vector2[geometry.scrolls.Count];
            foreach (var scroll in geometry.scrolls)
                if (scroll.material != null) scroll.material.SetVector("_Scroll", Vector4.zero);
        }

        private void Update()
        {
            if (geometry == null) return;
            float time = Time.time + timeOffset;
            foreach (var target in geometry.flickers)
            {
                float level = target.mode == 0
                    ? .88f + .12f * Mathf.Sin(time * 2.1f + target.phase)
                    : Faulty(time, target.phase);
                if (target.material != null)
                    target.material.SetFloat("_Intensity", target.baseIntensity * level);
                if (target.light != null)
                    target.light.intensity = target.lightBase * level;
            }
            if (scrollOffsets == null) return;
            for (int i = 0; i < geometry.scrolls.Count; i++)
            {
                var scroll = geometry.scrolls[i];
                if (scroll.material == null) continue;
                scrollOffsets[i] += scroll.speed * Time.deltaTime;
                float x = Mathf.Repeat(scrollOffsets[i].x, 1f);
                float y = Mathf.Repeat(scrollOffsets[i].y, 1f);
                scroll.material.SetVector("_Scroll", new Vector4(x, y, 0f, 0f));
            }
        }

        // Old fluorescents never quite die: long dips, a stutter, then a buzzing
        // recovery that is still not steady.
        private static float Faulty(float time, float phase)
        {
            float noise = Mathf.PerlinNoise(time * 1.9f + phase, phase * 3.1f + 1.7f);
            if (noise < .40f) return .08f;
            if (noise < .44f) return .48f + .18f * Mathf.Sin(time * 31f + phase * 7f);
            return .82f + .18f * Mathf.Sin(time * 24f + phase * 5f);
        }
    }
}
