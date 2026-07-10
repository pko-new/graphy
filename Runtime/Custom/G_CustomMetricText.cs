/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using TMPro;
using UnityEngine;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// Drives the per-metric label and value text. Throttled to ~8 Hz via
    /// the monitor's ShouldRefreshText() gate to avoid layout churn.
    /// </summary>
    [RequireComponent(typeof(G_CustomMetricMonitor))]
    public class G_CustomMetricText : MonoBehaviour
    {
        public TMP_Text LabelText;
        public TMP_Text ValueText;

        G_CustomMetricMonitor m_monitor;
        string m_format;

        static readonly Color GoodColor     = new Color32(118, 212, 58, 255);
        static readonly Color CautionColor  = new Color32(243, 232, 0, 255);
        static readonly Color CriticalColor = new Color32(220, 41, 30, 255);

        public void InitializeFor(G_CustomMetricMonitor monitor)
        {
            m_monitor = monitor;
            int dec = Mathf.Max(0, monitor.Metric.Decimals);
            m_format = "F" + dec;
            if (LabelText != null) LabelText.text = monitor.Metric.Label;
            ApplyValue();
        }

        void Update()
        {
            if (m_monitor == null) return;
            if (!m_monitor.ShouldRefreshText()) return;
            ApplyValue();
        }

        static readonly Color NoDataColor = new Color(0.6f, 0.6f, 0.6f, 1f);

        void ApplyValue()
        {
            if (ValueText == null) return;
            var metric = m_monitor.Metric;

            // Don't lie with green when we've never seen a sample. Many metrics
            // (e.g. ping) read 0 by default — that's "no data", not "perfect".
            if (m_monitor.SampleCount == 0)
            {
                ValueText.text = "—";
                ValueText.color = NoDataColor;
                return;
            }

            string unit = string.IsNullOrEmpty(metric.Unit) ? "" : (" " + metric.Unit);
            ValueText.text = m_monitor.Current.ToString(m_format) + unit;
            ValueText.color = ColorFor(m_monitor.Current, metric);
        }

        static Color ColorFor(float value, G_CustomMetric metric)
        {
            if (metric.HigherIsBetter)
            {
                if (value >= metric.GoodThreshold) return GoodColor;
                if (value >= metric.WarnThreshold) return CautionColor;
                return CriticalColor;
            }
            else
            {
                if (value <= metric.GoodThreshold) return GoodColor;
                if (value <= metric.WarnThreshold) return CautionColor;
                return CriticalColor;
            }
        }
    }
}
