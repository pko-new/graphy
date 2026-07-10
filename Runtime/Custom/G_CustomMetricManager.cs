/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Tayx.Graphy.UI;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// Owns the runtime container for stacked custom-metric rows. Created by
    /// GraphyManager on first registration — the host project doesn't need to
    /// modify the Graphy prefab. Implements IMovable so it can be repositioned
    /// like the other modules.
    /// </summary>
    public class G_CustomMetricManager : MonoBehaviour, IMovable, IModifiableState
    {
        const float ContainerWidth = 200f;
        const float Spacing = 4f;

        readonly Dictionary<string, G_CustomMetricRow> m_rows = new();
        RectTransform m_rectTransform;
        Vector2 m_origPosition;
        GraphyManager m_graphyManager;
        Shader m_graphShader;
        TMP_FontAsset m_font;
        GraphyManager.ModuleState m_state = GraphyManager.ModuleState.FULL;

        public int RowCount => m_rows.Count;

        /// <summary>
        /// Build a new container as a child of <paramref name="canvasRoot"/>. Anchored top-right
        /// by default; reposition via <see cref="SetPosition"/>.
        /// </summary>
        public static G_CustomMetricManager CreateUnder(GraphyManager graphyManager,
            Transform canvasRoot, Shader graphShader, TMP_FontAsset font)
        {
            var go = new GameObject("CustomMetrics", typeof(RectTransform));
            var rt = (RectTransform) go.transform;
            rt.SetParent(canvasRoot, false);

            // Default to top-right; offset down a bit so it doesn't overlap FPS module.
            rt.anchorMin = Vector2.one;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(1, 1);
            rt.sizeDelta = new Vector2(ContainerWidth, 0); // height grows with rows
            rt.anchoredPosition = new Vector2(0, -240);

            var vlg = go.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperRight;
            vlg.spacing = Spacing;
            vlg.padding = new RectOffset(0, 0, 0, 0);
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            var fitter = go.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var manager = go.AddComponent<G_CustomMetricManager>();
            manager.m_rectTransform = rt;
            manager.m_origPosition = rt.anchoredPosition;
            manager.m_graphyManager = graphyManager;
            manager.m_graphShader = graphShader;
            manager.m_font = font;
            return manager;
        }

        public bool Register(G_CustomMetric metric)
        {
            if (metric == null || string.IsNullOrEmpty(metric.Label) || metric.Sampler == null)
                return false;
            if (m_rows.ContainsKey(metric.Label))
                return false;

            var bg = m_graphyManager != null && m_graphyManager.Background
                ? m_graphyManager.BackgroundColor : new Color(0, 0, 0, 0.3f);
            var row = G_CustomMetricRow.Build(transform, metric, m_graphShader, m_font, bg);
            m_rows[metric.Label] = row;

            // Hide if currently OFF
            if (m_state == GraphyManager.ModuleState.OFF)
                row.gameObject.SetActive(false);
            return true;
        }

        public bool Unregister(string label)
        {
            if (string.IsNullOrEmpty(label)) return false;
            if (!m_rows.TryGetValue(label, out var row)) return false;
            m_rows.Remove(label);
            if (row != null)
            {
                if (Application.isPlaying) Destroy(row.gameObject);
                else DestroyImmediate(row.gameObject);
            }
            return true;
        }

        public void SetPosition(GraphyManager.ModulePosition newModulePosition, Vector2 offset)
        {
            if (m_rectTransform == null) return;
            if (newModulePosition == GraphyManager.ModulePosition.FREE) return;

            m_rectTransform.anchoredPosition = m_origPosition;
            float xSideOffset = Mathf.Abs(m_rectTransform.anchoredPosition.x) + offset.x;
            float ySideOffset = Mathf.Abs(m_rectTransform.anchoredPosition.y) + offset.y;

            switch (newModulePosition)
            {
                case GraphyManager.ModulePosition.TOP_LEFT:
                    m_rectTransform.anchorMin = Vector2.up;
                    m_rectTransform.anchorMax = Vector2.up;
                    m_rectTransform.pivot = Vector2.up;
                    m_rectTransform.anchoredPosition = new Vector2(xSideOffset, -ySideOffset);
                    break;
                case GraphyManager.ModulePosition.TOP_RIGHT:
                    m_rectTransform.anchorMin = Vector2.one;
                    m_rectTransform.anchorMax = Vector2.one;
                    m_rectTransform.pivot = Vector2.one;
                    m_rectTransform.anchoredPosition = new Vector2(-xSideOffset, -ySideOffset);
                    break;
                case GraphyManager.ModulePosition.BOTTOM_LEFT:
                    m_rectTransform.anchorMin = Vector2.zero;
                    m_rectTransform.anchorMax = Vector2.zero;
                    m_rectTransform.pivot = Vector2.zero;
                    m_rectTransform.anchoredPosition = new Vector2(xSideOffset, ySideOffset);
                    break;
                case GraphyManager.ModulePosition.BOTTOM_RIGHT:
                    m_rectTransform.anchorMin = Vector2.right;
                    m_rectTransform.anchorMax = Vector2.right;
                    m_rectTransform.pivot = Vector2.right;
                    m_rectTransform.anchoredPosition = new Vector2(-xSideOffset, ySideOffset);
                    break;
            }
        }

        public void SetState(GraphyManager.ModuleState state, bool silentUpdate = false)
        {
            m_state = state;
            bool active = state != GraphyManager.ModuleState.OFF;
            foreach (var row in m_rows.Values)
            {
                if (row != null) row.gameObject.SetActive(active);
            }
        }
    }
}
