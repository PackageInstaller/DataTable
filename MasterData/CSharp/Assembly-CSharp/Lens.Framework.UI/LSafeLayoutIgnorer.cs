using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LSafeLayoutIgnorer : MonoBehaviour
{
	private RectTransform m_RectTransform;

	private LSafeLayout m_ParentSafeLayout;

	private Canvas _rootCanvas;

	private RectTransform m_CanvasRectTransform;

	private Vector2 m_OriginalSize;

	private Vector2 m_OriginalPosition;

	private bool m_Initialized;

	private void Awake()
	{
		m_RectTransform = transform as RectTransform;
		FindParentSafeLayout();
		FindCanvas();
		SaveOriginalValues();
	}

	private void OnEnable()
	{
		if (!m_Initialized)
		{
			SaveOriginalValues();
		}
	}

	private void LateUpdate()
	{
		if (m_ParentSafeLayout != null && _rootCanvas != null)
		{
			CompensateForSafeLayout();
		}
	}

	private void FindParentSafeLayout()
	{
		Transform parent = transform.parent;
		while (parent != null)
		{
			m_ParentSafeLayout = parent.GetComponent<LSafeLayout>();
			if (!(m_ParentSafeLayout != null))
			{
				parent = parent.parent;
				continue;
			}
			break;
		}
	}

	private void FindCanvas()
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

	private void SaveOriginalValues()
	{
		if (m_RectTransform != null)
		{
			m_OriginalSize = m_RectTransform.sizeDelta;
			m_OriginalPosition = m_RectTransform.anchoredPosition;
			m_Initialized = true;
		}
	}

	private void CompensateForSafeLayout()
	{
		if (m_Initialized && !(m_RectTransform == null) && !(_rootCanvas == null))
		{
			RectTransform rectTransform = m_ParentSafeLayout.transform as RectTransform;
			float x = GetViewSize().x;
			float num = rectTransform.rect.width / x;
			if (Mathf.Approximately(num, 1f))
			{
				m_RectTransform.anchoredPosition = m_OriginalPosition;
				return;
			}
			float num2 = 1f / num;
			Vector2 vector = m_RectTransform.pivot - new Vector2(0.5f, 0.5f);
			float width = rectTransform.rect.width;
			float num3 = (num2 - 1f) * width * vector.x;
			Vector2 originalPosition = m_OriginalPosition;
			originalPosition.x += num3;
			m_RectTransform.anchoredPosition = originalPosition;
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
}
