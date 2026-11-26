using System.Collections.Generic;
using Lens.Gameplay.Struct;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LFullScreenFitter : MonoBehaviour
{
	private enum FitType
	{
		All,
		Horizontal,
		Vertical,
		HorizontalFree,
		VerticalFree,
		AllFree,
		AllStretch
	}

	[SerializeField]
	private Vector2 horizontalSizeRange = new Vector2(0f, 1f);

	[SerializeField]
	private Vector2 verticalSizeRange = new Vector2(0f, 1f);

	[SerializeField]
	private LImage targetImage;

	[SerializeField]
	private bool matchViewSizeExactly;

	[SerializeField]
	private FitType fitType;

	[SerializeField]
	private bool centerToCanvas;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private ScreenOrientation _lastOrientation;

	private Canvas _rootCanvas;

	private Vector2 _lastViewSize;

	[Tooltip("指定分辨率下的偏移坐标。 key为分辨率， value为偏移坐标")]
	public SerializableDictionary<Vector2, Vector2> SpecialAbsolutionPosDic = new SerializableDictionary<Vector2, Vector2>();

	private void Awake()
	{
		if (targetImage == null)
		{
			targetImage = GetComponent<LImage>();
		}
		FindRootCanvas();
		CacheScreenParams();
		AdaptImageToScreen();
	}

	private void OnEnable()
	{
		AdaptImageToScreen();
	}

	private void Update()
	{
		if (HasScreenChanged())
		{
			CacheScreenParams();
			AdaptImageToScreen();
		}
	}

	private void FindRootCanvas()
	{
		Canvas[] componentsInParent = GetComponentsInParent<Canvas>();
		if (componentsInParent.Length != 0)
		{
			for (int num = componentsInParent.Length - 1; num >= 0; num--)
			{
				if (componentsInParent[num].isRootCanvas)
				{
					_rootCanvas = componentsInParent[num];
					break;
				}
			}
			if (_rootCanvas == null && componentsInParent.Length != 0)
			{
				_rootCanvas = componentsInParent[0];
			}
		}
		if (_rootCanvas == null)
		{
			Canvas[] array = Object.FindObjectsOfType<Canvas>();
			foreach (Canvas canvas in array)
			{
				if (canvas.isRootCanvas)
				{
					_rootCanvas = canvas;
					break;
				}
			}
		}
		_ = _rootCanvas == null;
	}

	private Vector2 GetViewSize()
	{
		if (_rootCanvas == null)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (_rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay || _rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = _rootCanvas.renderingDisplaySize;
			float scaleFactor = _rootCanvas.scaleFactor;
			return new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		RectTransform component = _rootCanvas.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return new Vector2(Screen.width, Screen.height);
	}

	private void CacheScreenParams()
	{
		_lastScreenWidth = Screen.width;
		_lastScreenHeight = Screen.height;
		_lastOrientation = Screen.orientation;
		_lastViewSize = GetViewSize();
	}

	private bool HasScreenChanged()
	{
		bool num = _lastScreenWidth != Screen.width || _lastScreenHeight != Screen.height || _lastOrientation != Screen.orientation;
		Vector2 viewSize = GetViewSize();
		bool flag = _lastViewSize != viewSize;
		return num | flag;
	}

	private void ApplyCanvasFreeAdapt(RectTransform rectTransform, bool fitHorizontal, bool fitVertical)
	{
		if (_rootCanvas == null)
		{
			return;
		}
		RectTransform component = _rootCanvas.GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector3[] array = new Vector3[4];
			component.GetWorldCorners(array);
			Vector3 vector = array[0];
			Vector3 vector2 = array[2];
			float num = vector2.x - vector.x;
			float num2 = vector2.y - vector.y;
			Vector3 lossyScale = rectTransform.lossyScale;
			float num3 = (Mathf.Approximately(lossyScale.x, 0f) ? 1f : lossyScale.x);
			float num4 = (Mathf.Approximately(lossyScale.y, 0f) ? 1f : lossyScale.y);
			Vector2 anchorMin = rectTransform.anchorMin;
			Vector2 anchorMax = rectTransform.anchorMax;
			Vector2 pivot = rectTransform.pivot;
			Vector3 position = rectTransform.position;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			if (fitHorizontal)
			{
				float num5 = vector.x + horizontalSizeRange.x * num;
				float num6 = vector.x + horizontalSizeRange.y * num;
				float x = (num5 + num6) * 0.5f;
				float num7 = num6 - num5;
				anchorMin.x = 0.5f;
				anchorMax.x = 0.5f;
				pivot.x = 0.5f;
				position.x = x;
				sizeDelta.x = num7 / num3;
			}
			if (fitVertical)
			{
				float num8 = vector.y + verticalSizeRange.x * num2;
				float num9 = vector.y + verticalSizeRange.y * num2;
				float y = (num8 + num9) * 0.5f;
				float num10 = num9 - num8;
				anchorMin.y = 0.5f;
				anchorMax.y = 0.5f;
				pivot.y = 0.5f;
				position.y = y;
				sizeDelta.y = num10 / num4;
			}
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
			rectTransform.position = position;
			rectTransform.sizeDelta = sizeDelta;
		}
	}

	private void AdaptImageToScreen()
	{
		RectTransform rectTransform = transform as RectTransform;
		if (fitType == FitType.AllFree || fitType == FitType.HorizontalFree || fitType == FitType.VerticalFree)
		{
			switch (fitType)
			{
			case FitType.AllFree:
				ApplyCanvasFreeAdapt(rectTransform, fitHorizontal: true, fitVertical: true);
				break;
			case FitType.HorizontalFree:
				ApplyCanvasFreeAdapt(rectTransform, fitHorizontal: true, fitVertical: false);
				break;
			case FitType.VerticalFree:
				ApplyCanvasFreeAdapt(rectTransform, fitHorizontal: false, fitVertical: true);
				break;
			}
			return;
		}
		if (centerToCanvas && _rootCanvas != null)
		{
			RectTransform component = _rootCanvas.GetComponent<RectTransform>();
			if (component != null)
			{
				Vector3[] array = new Vector3[4];
				component.GetWorldCorners(array);
				Vector3 vector = (array[0] + array[2]) * 0.5f;
				Vector3[] array2 = new Vector3[4];
				rectTransform.GetWorldCorners(array2);
				Vector3 vector2 = (array2[0] + array2[2]) * 0.5f;
				Vector3 vector3 = vector - vector2;
				switch (fitType)
				{
				case FitType.All:
				case FitType.AllStretch:
					rectTransform.position += vector3;
					break;
				case FitType.Horizontal:
					rectTransform.position += new Vector3(vector3.x, 0f, 0f);
					break;
				case FitType.Vertical:
					rectTransform.position += new Vector3(0f, vector3.y, 0f);
					break;
				}
			}
		}
		switch (fitType)
		{
		case FitType.All:
		case FitType.AllStretch:
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			break;
		case FitType.Horizontal:
			rectTransform.anchorMin = new Vector2(0.5f, rectTransform.anchorMin.y);
			rectTransform.anchorMax = new Vector2(0.5f, rectTransform.anchorMax.y);
			rectTransform.pivot = new Vector2(0.5f, rectTransform.pivot.y);
			break;
		case FitType.Vertical:
			rectTransform.anchorMin = new Vector2(rectTransform.anchorMin.x, 0.5f);
			rectTransform.anchorMax = new Vector2(rectTransform.anchorMax.x, 0.5f);
			rectTransform.pivot = new Vector2(rectTransform.pivot.x, 0.5f);
			break;
		}
		Vector2 viewSize = GetViewSize();
		if (matchViewSizeExactly || targetImage == null || targetImage.sprite == null)
		{
			switch (fitType)
			{
			case FitType.All:
			case FitType.AllStretch:
				rectTransform.sizeDelta = viewSize;
				break;
			case FitType.Horizontal:
				rectTransform.sizeDelta = new Vector2(viewSize.x, rectTransform.sizeDelta.y);
				break;
			case FitType.Vertical:
				rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, viewSize.y);
				break;
			case FitType.HorizontalFree:
			case FitType.VerticalFree:
			case FitType.AllFree:
				break;
			}
			return;
		}
		if (fitType == FitType.AllStretch)
		{
			ApplyInverseSlicedStretch(rectTransform, viewSize);
			ApplySpecialAbsolutionPos(rectTransform);
			return;
		}
		float num = (float)targetImage.sprite.texture.width / (float)targetImage.sprite.texture.height;
		float num2 = viewSize.x / viewSize.y;
		Vector2 vector4 = new Vector2(targetImage.sprite.texture.width, targetImage.sprite.texture.height);
		float num3;
		float num4;
		if (num <= num2)
		{
			num3 = viewSize.x / vector4.x;
			num4 = num3;
		}
		else
		{
			num4 = viewSize.y / vector4.y;
			num3 = num4;
		}
		switch (fitType)
		{
		case FitType.All:
			rectTransform.sizeDelta = new Vector2(vector4.x * num3, vector4.y * num4);
			break;
		case FitType.Horizontal:
			rectTransform.sizeDelta = new Vector2(vector4.x * num3, rectTransform.sizeDelta.y);
			break;
		case FitType.Vertical:
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, vector4.y * num4);
			break;
		}
		ApplySpecialAbsolutionPos(rectTransform);
	}

	private void ApplyInverseSlicedStretch(RectTransform rectTransform, Vector2 viewSize)
	{
		Sprite overrideSprite = targetImage.overrideSprite;
		float num = targetImage.pixelsPerUnit * targetImage.pixelsPerUnitMultiplier;
		if (num <= 0f)
		{
			num = 1f;
		}
		Vector4 border = overrideSprite.border;
		rectTransform.sizeDelta = new Vector2(viewSize.x + (border.x + border.z) / num, viewSize.y + (border.y + border.w) / num);
	}

	private void ApplySpecialAbsolutionPos(RectTransform rectTransform)
	{
		float num = (float)Screen.width / (float)Screen.height;
		foreach (KeyValuePair<Vector2, Vector2> item in SpecialAbsolutionPosDic)
		{
			float num2 = item.Key.x;
			if (num2 <= 0f)
			{
				num2 = 0f;
			}
			float num3 = item.Key.y;
			if (num3 <= 0f)
			{
				num3 = 999f;
			}
			if (num >= num2 && num <= num3)
			{
				rectTransform.anchoredPosition = new Vector2(item.Value.x, item.Value.y);
				break;
			}
		}
	}
}
