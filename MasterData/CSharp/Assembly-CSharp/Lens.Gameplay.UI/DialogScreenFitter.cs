using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Lens.Gameplay.UI;

[RequireComponent(typeof(RectTransform))]
public class DialogScreenFitter : MonoBehaviour
{
	private sealed class ChildFitItem
	{
		public RectTransform rect;

		public bool isScaleMode;

		public Vector2 designResolution;

		public bool isCustomResolution;
	}

	private static readonly HashSet<string> ScaleModeChildren = new HashSet<string> { "node_movie", "node_live2d" };

	private const float ReferenceHeight = 1350f;

	private const float DefaultAspect = 1.7777778f;

	[Header("调试信息")]
	[SerializeField]
	private Canvas rootCanvas;

	[SerializeField]
	private bool showDebugInfo = true;

	[SerializeField]
	private float screenAspectRatio;

	[SerializeField]
	private int lastScreenWidth;

	[SerializeField]
	private int lastScreenHeight;

	[SerializeField]
	private ScreenOrientation lastOrientation;

	[SerializeField]
	private Vector2 lastViewSize;

	private RectTransform rectTransform;

	private Vector2 m_DefaultResolution = new Vector2(2400f, 1350f);

	private readonly List<ChildFitItem> m_ChildFitList = new List<ChildFitItem>();

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		FindRootCanvas();
		CacheScreenParams();
		SetCenterAnchor();
		CacheChildren();
		ApplyScreenFitting();
	}

	private void CacheChildren()
	{
		m_ChildFitList.Clear();
		for (int i = 0; i < this.rectTransform.childCount; i++)
		{
			RectTransform rectTransform = this.rectTransform.GetChild(i) as RectTransform;
			if (!(rectTransform == null))
			{
				ChildFitItem childFitItem = new ChildFitItem();
				childFitItem.rect = rectTransform;
				childFitItem.isScaleMode = ScaleModeChildren.Contains(rectTransform.name);
				childFitItem.designResolution = m_DefaultResolution;
				childFitItem.isCustomResolution = false;
				m_ChildFitList.Add(childFitItem);
			}
		}
	}

	private void Update()
	{
		if (HasScreenChanged())
		{
			CacheScreenParams();
			ApplyScreenFitting();
		}
	}

	public void SetDefaultResolution(float width, float height)
	{
		m_DefaultResolution = new Vector2(width, height);
		for (int i = 0; i < m_ChildFitList.Count; i++)
		{
			ChildFitItem childFitItem = m_ChildFitList.get_Item(i);
			if (!childFitItem.isCustomResolution)
			{
				childFitItem.designResolution = m_DefaultResolution;
			}
		}
		ApplyScreenFitting();
	}

	public void SetDefaultAspect(float aspectRatio)
	{
		SetDefaultResolution(1350f * aspectRatio, 1350f);
	}

	public void SetNodeResolution(string nodeName, float width, float height)
	{
		ChildFitItem childFitItem = FindChild(nodeName);
		if (childFitItem != null)
		{
			childFitItem.designResolution = new Vector2(width, height);
			childFitItem.isCustomResolution = true;
			ApplyScreenFitting();
		}
	}

	public void SetNodeAspect(string nodeName, float aspectRatio)
	{
		SetNodeResolution(nodeName, 1350f * aspectRatio, 1350f);
	}

	public void ResetNodeResolution(string nodeName)
	{
		ChildFitItem childFitItem = FindChild(nodeName);
		if (childFitItem != null && childFitItem.isCustomResolution)
		{
			childFitItem.designResolution = m_DefaultResolution;
			childFitItem.isCustomResolution = false;
			ApplyScreenFitting();
		}
	}

	private ChildFitItem FindChild(string nodeName)
	{
		for (int i = 0; i < m_ChildFitList.Count; i++)
		{
			if (m_ChildFitList.get_Item(i).rect.name.MEquals(nodeName))
			{
				return m_ChildFitList.get_Item(i);
			}
		}
		return null;
	}

	private void ApplyScreenFitting()
	{
		if (!(rectTransform == null))
		{
			Vector2 viewSize = GetViewSize();
			screenAspectRatio = ((viewSize.y > 0f) ? (viewSize.x / viewSize.y) : 0f);
			for (int i = 0; i < m_ChildFitList.Count; i++)
			{
				ApplyChildFitting(m_ChildFitList.get_Item(i), viewSize);
			}
		}
	}

	private void ApplyChildFitting(ChildFitItem item, Vector2 screenResolution)
	{
		Vector2 designResolution = item.designResolution;
		if (!(designResolution.x <= 0f) && !(designResolution.y <= 0f))
		{
			float num = Mathf.Max(screenResolution.x / designResolution.x, screenResolution.y / designResolution.y);
			if (item.isScaleMode)
			{
				item.rect.localScale = new Vector3(num, num, 1f);
				item.rect.sizeDelta = designResolution;
			}
			else
			{
				item.rect.sizeDelta = new Vector2(designResolution.x * num, designResolution.y * num);
			}
			_ = showDebugInfo;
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
					rootCanvas = componentsInParent[num];
					break;
				}
			}
			if (rootCanvas == null && componentsInParent.Length != 0)
			{
				rootCanvas = componentsInParent[0];
			}
		}
		if (rootCanvas == null)
		{
			Canvas[] array = Object.FindObjectsOfType<Canvas>();
			foreach (Canvas canvas in array)
			{
				if (canvas.isRootCanvas)
				{
					rootCanvas = canvas;
					break;
				}
			}
		}
		_ = rootCanvas == null;
	}

	private void SetCenterAnchor()
	{
		if (!(rectTransform == null))
		{
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
		}
	}

	private bool HasScreenChanged()
	{
		bool num = lastScreenWidth != Screen.width || lastScreenHeight != Screen.height || lastOrientation != Screen.orientation;
		Vector2 viewSize = GetViewSize();
		bool flag = lastViewSize != viewSize;
		return num | flag;
	}

	private void CacheScreenParams()
	{
		lastScreenWidth = Screen.width;
		lastScreenHeight = Screen.height;
		lastOrientation = Screen.orientation;
		lastViewSize = GetViewSize();
	}

	private Vector2 GetViewSize()
	{
		if (rootCanvas == null)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay || rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = rootCanvas.renderingDisplaySize;
			float scaleFactor = rootCanvas.scaleFactor;
			return new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		RectTransform component = rootCanvas.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return new Vector2(Screen.width, Screen.height);
	}

	[ContextMenu("重置缩放")]
	public void ResetScale()
	{
		for (int i = 0; i < m_ChildFitList.Count; i++)
		{
			ChildFitItem childFitItem = m_ChildFitList.get_Item(i);
			if (childFitItem.isScaleMode)
			{
				childFitItem.rect.localScale = Vector3.one;
			}
			childFitItem.rect.sizeDelta = childFitItem.designResolution;
		}
	}
}
