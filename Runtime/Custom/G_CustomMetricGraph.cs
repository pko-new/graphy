/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using UnityEngine;
using UnityEngine.UI;
using Tayx.Graphy.Graph;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// Drives the custom metric's shader graph. Reuses the standard Graphy
    /// graph shader unchanged — for "lower-is-better" metrics, samples are
    /// inverted (1 - raw/scaleMax) so the shader's "higher = good" branch
    /// renders the right colors.
    /// Same Image + G_GraphShader pattern as the FPS module.
    /// </summary>
    [RequireComponent(typeof(G_CustomMetricMonitor))]
    public class G_CustomMetricGraph : G_Graph
    {
        public Image GraphImage;
        public Shader Shader;

        G_CustomMetricMonitor m_monitor;
        G_GraphShader m_shader;
        float[] m_displayValues;
        float m_scaleMax;
        bool m_initialized;

        // Visual tuning
        static readonly Color GoodColor     = new Color32(118, 212, 58, 255);
        static readonly Color CautionColor  = new Color32(243, 232, 0, 255);
        static readonly Color CriticalColor = new Color32(220, 41, 30, 255);

        public void InitializeFor(G_CustomMetricMonitor monitor, Shader shader)
        {
            m_monitor = monitor;
            Shader = shader;

            m_shader = new G_GraphShader { Image = GraphImage };
            m_shader.ArrayMaxSize = G_GraphShader.ArrayMaxSizeFull;
            m_shader.Image.material = new Material(Shader);
            m_shader.InitializeShader();

            int n = Mathf.Min(monitor.Samples.Length, G_GraphShader.ArrayMaxSizeFull);
            m_displayValues = new float[n];
            m_shader.ShaderArrayValues = m_displayValues;

            m_shader.GoodColor = GoodColor;
            m_shader.CautionColor = CautionColor;
            m_shader.CriticalColor = CriticalColor;
            m_shader.UpdateColors();
            m_shader.UpdateArrayValuesLength();

            m_scaleMax = Mathf.Max(monitor.Metric.WarnThreshold * 2f, 1f);
            m_initialized = true;
        }

        void Update()
        {
            if (!m_initialized || m_monitor == null) return;
            UpdateGraph();
        }

        protected override void UpdateGraph()
        {
            var metric = m_monitor.Metric;
            int cap = m_monitor.Samples.Length;
            int count = m_monitor.SampleCount;
            int newestPos = (m_monitor.SampleIndex - 1 + cap) % cap;
            int n = m_displayValues.Length;

            float observedMax = m_monitor.Max;
            float floorMax = Mathf.Max(metric.WarnThreshold * 2f, 1f);
            float targetMax = Mathf.Max(floorMax, observedMax * 1.1f);
            if (targetMax > m_scaleMax) m_scaleMax = targetMax;

            for (int i = 0; i < n; i++)
            {
                int srcOffset = n - 1 - i;
                float raw = 0f;
                if (srcOffset < count)
                {
                    int srcIdx = (newestPos - srcOffset + cap) % cap;
                    raw = m_monitor.Samples[srcIdx];
                }
                m_displayValues[i] = NormalizeForShader(raw, m_scaleMax, metric);
            }

            m_shader.UpdatePoints();
            m_shader.Average = NormalizeForShader(m_monitor.Average, m_scaleMax, metric);
            m_shader.UpdateAverage();
            m_shader.GoodThreshold = NormalizeForShader(metric.GoodThreshold, m_scaleMax, metric);
            m_shader.CautionThreshold = NormalizeForShader(metric.WarnThreshold, m_scaleMax, metric);
            m_shader.UpdateThresholds();
        }

        protected override void CreatePoints() { /* handled by InitializeFor */ }

        static float NormalizeForShader(float raw, float scaleMax, G_CustomMetric metric)
        {
            if (scaleMax <= 0) return 0;
            float clamped = Mathf.Clamp(raw, 0, scaleMax);
            float normalized = clamped / scaleMax;
            return metric.HigherIsBetter ? normalized : (1f - normalized);
        }
    }
}
