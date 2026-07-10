/* ---------------------------------------
 * Custom Metrics extension for Graphy.
 * MIT licensed, same as the rest of Graphy.
 * -------------------------------------*/

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tayx.Graphy.Custom
{
    /// <summary>
    /// One row in the custom-metrics container. Built entirely in code (no prefab)
    /// so the fork ships zero new asset files. Layout: text bar on top, graph below.
    /// </summary>
    public class G_CustomMetricRow : MonoBehaviour
    {
        const float RowWidth = 280f;
        const float TextHeight = 36f;
        const float GraphHeight = 50f;
        const float Padding = 4f;
        const float FontSize = 24f;

        public G_CustomMetricMonitor Monitor { get; private set; }
        public G_CustomMetricGraph Graph { get; private set; }
        public G_CustomMetricText TextDriver { get; private set; }

        public static G_CustomMetricRow Build(Transform parent, G_CustomMetric metric,
                                              Shader graphShader, TMP_FontAsset font, Color background)
        {
            var rowGo = new GameObject("Row_" + metric.Label, typeof(RectTransform));
            var rowRt = (RectTransform) rowGo.transform;
            rowRt.SetParent(parent, false);
            rowRt.sizeDelta = new Vector2(RowWidth, TextHeight + GraphHeight + Padding * 2);

            // Background
            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer));
            var bgRt = (RectTransform) bgGo.transform;
            bgRt.SetParent(rowRt, false);
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            var bgImage = bgGo.AddComponent<Image>();
            bgImage.color = background;
            bgImage.raycastTarget = false;

            // Text bar (top)
            var textBar = new GameObject("TextBar", typeof(RectTransform));
            var textBarRt = (RectTransform) textBar.transform;
            textBarRt.SetParent(rowRt, false);
            textBarRt.anchorMin = new Vector2(0, 1);
            textBarRt.anchorMax = new Vector2(1, 1);
            textBarRt.pivot = new Vector2(0.5f, 1);
            textBarRt.sizeDelta = new Vector2(0, TextHeight);
            textBarRt.anchoredPosition = new Vector2(0, -Padding);

            var labelGo = new GameObject("Label", typeof(RectTransform));
            var labelRt = (RectTransform) labelGo.transform;
            labelRt.SetParent(textBarRt, false);
            labelRt.anchorMin = new Vector2(0, 0);
            labelRt.anchorMax = new Vector2(0.5f, 1);
            labelRt.offsetMin = new Vector2(Padding * 2, 0);
            labelRt.offsetMax = Vector2.zero;
            var labelText = labelGo.AddComponent<TextMeshProUGUI>();
            labelText.font = font;
            labelText.fontSize = FontSize;
            labelText.alignment = TextAlignmentOptions.MidlineLeft;
            labelText.color = Color.white;
            labelText.raycastTarget = false;

            var valueGo = new GameObject("Value", typeof(RectTransform));
            var valueRt = (RectTransform) valueGo.transform;
            valueRt.SetParent(textBarRt, false);
            valueRt.anchorMin = new Vector2(0.5f, 0);
            valueRt.anchorMax = new Vector2(1, 1);
            valueRt.offsetMin = Vector2.zero;
            valueRt.offsetMax = new Vector2(-Padding * 2, 0);
            var valueText = valueGo.AddComponent<TextMeshProUGUI>();
            valueText.font = font;
            valueText.fontSize = FontSize;
            valueText.alignment = TextAlignmentOptions.MidlineRight;
            valueText.color = Color.white;
            valueText.raycastTarget = false;

            // Graph image (bottom). Same UI.Image + 2x2 sprite pattern as the FPS module
            // so the shader has geometry to render on.
            var graphGo = new GameObject("Graph", typeof(RectTransform), typeof(CanvasRenderer));
            var graphRt = (RectTransform) graphGo.transform;
            graphRt.SetParent(rowRt, false);
            graphRt.anchorMin = new Vector2(0, 0);
            graphRt.anchorMax = new Vector2(1, 0);
            graphRt.pivot = new Vector2(0.5f, 0);
            graphRt.sizeDelta = new Vector2(-Padding * 2, GraphHeight);
            graphRt.anchoredPosition = new Vector2(0, Padding);
            var graphImage = graphGo.AddComponent<Image>();
            graphImage.sprite = LoadGraphSprite();
            graphImage.raycastTarget = false;

            // Wire components
            var monitor = rowGo.AddComponent<G_CustomMetricMonitor>();
            var graph = rowGo.AddComponent<G_CustomMetricGraph>();
            graph.GraphImage = graphImage;
            var textDriver = rowGo.AddComponent<G_CustomMetricText>();
            textDriver.LabelText = labelText;
            textDriver.ValueText = valueText;

            monitor.Bind(metric);
            graph.InitializeFor(monitor, graphShader);
            textDriver.InitializeFor(monitor);

            var row = rowGo.AddComponent<G_CustomMetricRow>();
            row.Monitor = monitor;
            row.Graph = graph;
            row.TextDriver = textDriver;
            return row;
        }

        static Sprite s_cachedGraphSprite;

        /// <summary>
        /// Build a 1x1 white Sprite once and reuse for all metric graphs.
        /// The shader paints over it; we just need geometry from the Image mesh.
        /// </summary>
        static Sprite LoadGraphSprite()
        {
            if (s_cachedGraphSprite != null) return s_cachedGraphSprite;
            var tex = Texture2D.whiteTexture;
            s_cachedGraphSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f));
            s_cachedGraphSprite.name = "GraphyCustomMetric_GraphSprite";
            return s_cachedGraphSprite;
        }
    }
}
