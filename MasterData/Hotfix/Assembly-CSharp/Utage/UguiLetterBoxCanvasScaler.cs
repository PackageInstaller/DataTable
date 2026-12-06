using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[ExecuteInEditMode]
[RequireComponent(typeof(Canvas))]
[AddComponentMenu("Utage/Lib/UI/UguiLetterBoxCanvasScaler")]
public class UguiLetterBoxCanvasScaler : UguiLayoutControllerBase, ILayoutSelfController, ILayoutController
{
	private Canvas canvas;

	private LetterBoxCamera letterBoxCamera;

	private CanvasScaler canvasScaler;

	public Canvas Canvas
	{
		get
		{
			if (canvas == null)
			{
				canvas = GetComponent<Canvas>();
			}
			return canvas;
		}
	}

	public LetterBoxCamera LetterBoxCamera
	{
		get
		{
			if (letterBoxCamera == null)
			{
				if (Canvas.worldCamera == null)
				{
					if (!IsPrefabAsset())
					{
						Debug.LogError("Canvas worldCamera is null");
					}
				}
				else
				{
					letterBoxCamera = Canvas.worldCamera.GetComponent<LetterBoxCamera>();
				}
			}
			return letterBoxCamera;
		}
	}

	public CanvasScaler CanvasScaler
	{
		get
		{
			if (canvasScaler == null)
			{
				canvasScaler = gameObject.GetComponent<CanvasScaler>();
			}
			return canvasScaler;
		}
	}

	private void Start()
	{
		UpdateScalar();
	}

	protected override void Update()
	{
		Vector2 currentSize = LetterBoxCamera.CurrentSize;
		if (!Mathf.Approximately(currentSize.x, CachedRectTransform.sizeDelta.x) || !Mathf.Approximately(currentSize.y, CachedRectTransform.sizeDelta.y))
		{
			SetDirty();
			return;
		}
		float a = 1f / (float)LetterBoxCamera.PixelsToUnits;
		if (!Mathf.Approximately(a, CachedRectTransform.localScale.x) || !Mathf.Approximately(a, CachedRectTransform.localScale.y) || !Mathf.Approximately(a, CachedRectTransform.localScale.z))
		{
			SetDirty();
		}
	}

	private void UpdateScalar()
	{
		if (CanvasScaler != null)
		{
			CanvasScaler.dynamicPixelsPerUnit = (float)Screen.width * (float)Screen.height / (float)LetterBoxCamera.Height / (float)LetterBoxCamera.Width;
		}
	}

	public void SetLayoutHorizontal()
	{
		tracker.Clear();
		if (Canvas.renderMode != RenderMode.WorldSpace)
		{
			if (!IsPrefabAsset())
			{
				Debug.LogError("LetterBoxCanvas is not RenderMode.World");
			}
			return;
		}
		if (LetterBoxCamera == null)
		{
			if (!IsPrefabAsset())
			{
				Debug.LogError("LetterBoxCamera is null");
			}
			return;
		}
		tracker.Add(this, CachedRectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.Scale | DrivenTransformProperties.SizeDelta);
		RectTransform rectTransform = CachedRectTransform;
		Vector2 anchorMin = (CachedRectTransform.anchorMax = new Vector2(0.5f, 0.5f));
		rectTransform.anchorMin = anchorMin;
		CachedRectTransform.sizeDelta = LetterBoxCamera.CurrentSize;
		float num = 1f / (float)LetterBoxCamera.PixelsToUnits;
		CachedRectTransform.localScale = Vector3.one * num;
	}

	public void SetLayoutVertical()
	{
	}

	private bool IsPrefabAsset()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
