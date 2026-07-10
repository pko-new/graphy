/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using UnityEngine;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// Per-metric sampling, ring buffer, and rolling stats.
    /// Lives as a sibling component on each row's GameObject.
    /// </summary>
    public class G_CustomMetricMonitor : MonoBehaviour
    {
        public G_CustomMetric Metric { get; private set; }

        public float Current { get; private set; }
        public float Average { get; private set; }
        public float Min { get; private set; }
        public float Max { get; private set; }

        public float[] Samples => m_samples;
        public int SampleIndex => m_sampleIndex;
        public int SampleCount => m_sampleCount;

        float[] m_samples;
        int m_sampleIndex;
        int m_sampleCount;
        float m_textTimeAccum;
        const float TextUpdateInterval = 1f / 8f; // 8 Hz update for the text label

        public void Bind(G_CustomMetric metric)
        {
            Metric = metric;
            int cap = Mathf.Max(8, metric.SampleCount);
            m_samples = new float[cap];
            m_sampleIndex = 0;
            m_sampleCount = 0;
            Current = 0;
            Average = 0;
            Min = 0;
            Max = 0;
            m_textTimeAccum = TextUpdateInterval; // first sample on next Update
        }

        void Update()
        {
            if (Metric == null || Metric.Sampler == null || m_samples == null) return;

            // Sampler returns NaN when the underlying source has no real data yet
            // (e.g. ping before any RTT has been measured). Skip — better to render
            // an empty graph than to claim we got a 0.
            float v = Metric.Sampler();
            if (float.IsNaN(v)) return;

            m_samples[m_sampleIndex] = v;
            m_sampleIndex = (m_sampleIndex + 1) % m_samples.Length;
            if (m_sampleCount < m_samples.Length) m_sampleCount++;
            Current = v;

            // Recompute aggregates over the active range
            float sum = 0;
            float min = m_samples[0];
            float max = m_samples[0];
            for (int i = 0; i < m_sampleCount; i++)
            {
                float s = m_samples[i];
                sum += s;
                if (s < min) min = s;
                if (s > max) max = s;
            }
            Average = sum / m_sampleCount;
            Min = min;
            Max = max;

            m_textTimeAccum += Time.unscaledDeltaTime;
        }

        public bool ShouldRefreshText()
        {
            if (m_textTimeAccum < TextUpdateInterval) return false;
            m_textTimeAccum = 0;
            return true;
        }
    }
}
