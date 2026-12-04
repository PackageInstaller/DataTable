using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaAdjuster : MonoBehaviour
{
	[Header("安全区域模拟测试")]
	public SafeAreaTestParams editorTesting;

	[Header("安全区域调整比例")]
	public SafeAreaAdjustments adjustments = new SafeAreaAdjustments
	{
		left = 1f,
		right = 1f,
		top = 1f,
		bottom = 1f
	};

	private CanvasScaler _canvasScaler;

	private RectTransform _rectTransform;

	private Rect _lastSafeArea;

	public void Awake()
	{
		_canvasScaler = MonoSingleton<UIViewManager>.Instance.UIFrame.GetComponent<CanvasScaler>();
		_rectTransform = transform as RectTransform;
		adjustments.left = 1f;
		adjustments.right = 1f;
		adjustments.top = 0.2f;
		adjustments.bottom = 0.2f;
		ApplySafeArea();
	}

	private void Update()
	{
		if (_lastSafeArea != Screen.safeArea)
		{
			ApplySafeArea();
		}
	}

	private void ApplySafeArea()
	{
		_lastSafeArea = Screen.safeArea;
		if (_rectTransform.anchorMax == Vector2.one && _rectTransform.anchorMin == Vector2.zero)
		{
			float num = (float)Screen.width / (float)Screen.height;
			Vector2 referenceResolution = _canvasScaler.referenceResolution;
			float matchWidthOrHeight = _canvasScaler.matchWidthOrHeight;
			float b = referenceResolution.y * num;
			float a = referenceResolution.x / num;
			float num2 = Mathf.Lerp(referenceResolution.x, b, matchWidthOrHeight);
			float num3 = Mathf.Lerp(a, referenceResolution.y, matchWidthOrHeight);
			float num4 = ((float)Screen.width - Screen.safeArea.width) / 2f;
			float num5 = ((float)Screen.height - Screen.safeArea.height) / 2f;
			float x = num4 / (float)Screen.width * num2 * adjustments.left;
			float num6 = num4 / (float)Screen.width * num2 * adjustments.right;
			float num7 = num5 / (float)Screen.height * num3 * adjustments.top;
			float y = num5 / (float)Screen.height * num3 * adjustments.bottom;
			_rectTransform.offsetMin = new Vector2(x, y);
			_rectTransform.offsetMax = new Vector2(0f - num6, 0f - num7);
		}
	}
}
