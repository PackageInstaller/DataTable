using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LFullScreenScaleFitter : MonoBehaviour
{
	private enum ScaleMode
	{
		Cover,
		Contain,
		FitWidth,
		FitHeight
	}

	private enum EApplyMode
	{
		SetScale,
		OnlySetRectWidth,
		OnlySetRectHeight
	}

	[SerializeField]
	private RectTransform target;

	[SerializeField]
	private Vector2 overrideContentSize = new Vector2(2400f, 1350f);

	[SerializeField]
	private ScaleMode scaleMode;

	[SerializeField]
	private EApplyMode ApplyMode;

	[SerializeField]
	private bool centerToCanvas = true;

	[SerializeField]
	private bool useInitialLocalScale = true;

	[SerializeField]
	private bool hasLimit;

	[SerializeField]
	public float hasLimitSize;

	private Canvas _rootCanvas;

	private Vector2 _lastViewSize;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private ScreenOrientation _lastOrientation;

	private Vector3 _baseScale = Vector3.one;

	private Vector2 targetOriSize = Vector2.one;

	private void Awake()
	{
		if (target == null)
		{
			target = transform as RectTransform;
		}
		_baseScale = ((useInitialLocalScale && target != null) ? target.localScale : Vector3.one);
		targetOriSize = new Vector2(target.sizeDelta.x, target.sizeDelta.y);
		FindRootCanvas();
		CacheScreenParams();
		ApplyScale();
	}

	private void OnEnable()
	{
		ApplyScale();
	}

	private void Update()
	{
		if (HasScreenChanged())
		{
			CacheScreenParams();
			ApplyScale();
		}
	}

	public void ForceUpdateNow()
	{
		CacheScreenParams();
		ApplyScale();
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
		if (!(_rootCanvas == null))
		{
			return;
		}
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

	private Vector2 GetContentPixelSize()
	{
		if (overrideContentSize.x > 0f && overrideContentSize.y > 0f)
		{
			return overrideContentSize;
		}
		if (target != null)
		{
			Image component = target.GetComponent<Image>();
			if (component != null && component.sprite != null && component.sprite.texture != null)
			{
				return new Vector2(component.sprite.texture.width, component.sprite.texture.height);
			}
			RawImage component2 = target.GetComponent<RawImage>();
			if (component2 != null && component2.texture != null)
			{
				return new Vector2(component2.texture.width, component2.texture.height);
			}
			return target.rect.size;
		}
		return new Vector2(1920f, 1080f);
	}

	private void ApplyScale()
	{
		if (target == null)
		{
			return;
		}
		Vector2 viewSize = GetViewSize();
		Vector2 contentPixelSize = GetContentPixelSize();
		if (contentPixelSize.x <= 0.0001f || contentPixelSize.y <= 0.0001f)
		{
			target.localScale = _baseScale;
			return;
		}
		float num = viewSize.x / contentPixelSize.x;
		float num2 = viewSize.y / contentPixelSize.y;
		float num3 = 1f;
		switch (scaleMode)
		{
		case ScaleMode.Cover:
			num3 = Mathf.Max(num, num2);
			break;
		case ScaleMode.Contain:
			num3 = Mathf.Min(num, num2);
			break;
		case ScaleMode.FitWidth:
			num3 = num;
			break;
		case ScaleMode.FitHeight:
			num3 = num2;
			break;
		}
		if (hasLimit && num3 > hasLimitSize)
		{
			num3 = hasLimitSize;
		}
		if (ApplyMode == EApplyMode.SetScale)
		{
			target.localScale = _baseScale * num3;
		}
		else if (ApplyMode == EApplyMode.OnlySetRectWidth)
		{
			target.sizeDelta = new Vector2(targetOriSize.x * num3, targetOriSize.y);
		}
		else if (ApplyMode == EApplyMode.OnlySetRectHeight)
		{
			target.sizeDelta = new Vector2(targetOriSize.x, targetOriSize.y * num3);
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
				target.GetWorldCorners(array2);
				Vector3 vector2 = (array2[0] + array2[2]) * 0.5f;
				Vector3 vector3 = vector - vector2;
				target.position += vector3;
			}
		}
	}

	private void TestFitter()
	{
		CacheScreenParams();
		ApplyScale();
	}
}
