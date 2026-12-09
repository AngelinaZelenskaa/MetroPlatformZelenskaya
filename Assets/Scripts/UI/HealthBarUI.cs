using UnityEngine;
using UnityEngine.UI;

namespace MetroPlatformZelenskaya {
    /// <summary>Полоска HP в левом верхнем углу. Canvas создаётся сам, в сцене ничего настраивать не нужно.</summary>
    public class HealthBarUI : MonoBehaviour {
        [SerializeField] private PlayerHealth _health;
        [SerializeField] private Vector2 _size = new Vector2(260f, 28f);
        [SerializeField] private Vector2 _margin = new Vector2(20f, 20f);

        private Image _fill;

        private void Awake() {
            if (_health == null) _health = GetComponent<PlayerHealth>();
            BuildUI();
        }

        private void OnEnable() {
            if (_health != null) _health.HealthChanged += OnHealthChanged;
        }

        private void OnDisable() {
            if (_health != null) _health.HealthChanged -= OnHealthChanged;
        }

        private void Start() {
            if (_health != null) OnHealthChanged(_health.CurrentHealth, _health.MaxHealth);
        }

        private void OnHealthChanged(float current, float max) {
            if (_fill == null) return;
            float t = max > 0f ? current / max : 0f;
            _fill.rectTransform.anchorMax = new Vector2(t, 1f);
            _fill.color = Color.Lerp(new Color(0.85f, 0.15f, 0.15f), new Color(0.25f, 0.8f, 0.3f), t);
        }

        private void BuildUI() {
            var canvasGo = new GameObject("HealthBarCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var bg = CreateImage("Background", canvasGo.transform, new Color(0f, 0f, 0f, 0.6f));
            var bgRect = bg.rectTransform;
            bgRect.anchorMin = bgRect.anchorMax = bgRect.pivot = new Vector2(0f, 1f);
            bgRect.sizeDelta = _size;
            bgRect.anchoredPosition = new Vector2(_margin.x, -_margin.y);

            _fill = CreateImage("Fill", bg.transform, Color.green);
            var fillRect = _fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
        }

        private static Image CreateImage(string name, Transform parent, Color color) {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }
    }
}
