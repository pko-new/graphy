/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * Lets consumers register arbitrary samplers (ping, jitter, bandwidth, etc.)
 * without modifying the fork.
 *
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using System;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// Description of a custom metric to display in the Graphy HUD.
    /// Pass an instance to <c>GraphyManager.RegisterMetric</c>.
    ///
    /// All metrics are interpreted as "lower is better" by default — values below
    /// <see cref="GoodThreshold"/> render in the good color, values above
    /// <see cref="WarnThreshold"/> render in the critical color.
    /// Set <see cref="HigherIsBetter"/> to invert this for metrics like FPS.
    /// </summary>
    public class G_CustomMetric
    {
        /// <summary>Display name. Also serves as the registration key.</summary>
        public string Label;

        /// <summary>Unit suffix shown after the value (e.g., "ms", "kb/s"). Optional.</summary>
        public string Unit;

        /// <summary>Sampler invoked once per text update. Must be cheap and non-allocating.</summary>
        public Func<float> Sampler;

        /// <summary>Threshold below (or above, if HigherIsBetter) which the value is "good".</summary>
        public float GoodThreshold;

        /// <summary>Threshold below (or above, if HigherIsBetter) which the value is "warn".
        /// Beyond this, the value is "critical".</summary>
        public float WarnThreshold;

        /// <summary>If true, higher values are better (e.g., FPS). Default false (lower is better).</summary>
        public bool HigherIsBetter = false;

        /// <summary>Number of samples retained in the ring buffer. Defaults to 128.</summary>
        public int SampleCount = 128;

        /// <summary>Number of decimal places in the displayed value. Defaults to 1.</summary>
        public int Decimals = 1;
    }
}
