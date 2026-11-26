using System.Reflection;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(LScrollView))]
[DefaultExecutionOrder(100)]
public class LScrollViewVirtualCursorScroll : MonoBehaviour
{
	[SerializeField]
	private LScrollView m_ScrollView;

	[SerializeField]
	private bool m_OnlyWhenCursorInsideViewport = true;

	[Header("Scroll Control")]
	[SerializeField]
	private RectTransform m_ScrollControlBounds;

	[SerializeField]
	private float m_ScrollSensitivity = 0.3f;

	[SerializeField]
	private float m_BoundsEdgeThreshold = 2f;

	[Header("Gamepad Area")]
	[SerializeField]
	private bool m_RequireDefaultGamepadArea = true;

	[SerializeField]
	private string m_PageName;

	[SerializeField]
	private string m_RequiredAreaName = "Default";

	private readonly Vector3[] m_WorldCorners = new Vector3[4];

	private static MethodInfo s_UpdateBoundsMethod;

	private Rect m_FixedBoundsInViewportLocal;

	private bool m_HasFixedBoundsInViewport;

	private Camera m_ViewportCanvasCamera;

	private Vector2 m_FrozenCursorScreenPos;

	private bool m_IsCursorFrozen;

	private void Awake()
	{
		if (m_ScrollView == null)
		{
			m_ScrollView = GetComponent<LScrollView>();
		}
	}

	private void OnDisable()
	{
		m_IsCursorFrozen = false;
	}

	private void OnEnable()
	{
		CacheFixedBoundsInViewport();
	}

	private void LateUpdate()
	{
		if (!InputManager.IsEnableVirtualMouse || !InputManager.IsEnableGamePad)
		{
			m_IsCursorFrozen = false;
			return;
		}
		VirtualMouseInput virtualMouseInput = InputManager.GetSelfInstance()?.VirtualMouseInput;
		Mouse mouse = virtualMouseInput?.virtualMouse;
		if (mouse == null)
		{
			m_IsCursorFrozen = false;
			return;
		}
		if (m_RequireDefaultGamepadArea && !IsInRequiredGamepadArea())
		{
			if (!m_IsCursorFrozen)
			{
				m_FrozenCursorScreenPos = mouse.position.ReadValue();
				m_IsCursorFrozen = true;
			}
			virtualMouseInput.MoveToNewPosition(m_FrozenCursorScreenPos, Vector2.zero);
			return;
		}
		m_IsCursorFrozen = false;
		if (m_ScrollView == null || !m_ScrollView.isActiveAndEnabled)
		{
			return;
		}
		Vector2 vector = mouse.position.ReadValue();
		if ((m_OnlyWhenCursorInsideViewport && !RectTransformUtility.RectangleContainsScreenPoint(m_ScrollView.viewport, vector, m_ViewportCanvasCamera)) || !TryGetCursorViewportLocalPoint(vector, out var localPoint) || (m_ScrollControlBounds != null && m_HasFixedBoundsInViewport && !m_FixedBoundsInViewportLocal.Contains(localPoint)))
		{
			return;
		}
		Vector2 rawPointerDelta = mouse.delta.ReadValue();
		if (!(rawPointerDelta.sqrMagnitude < 0.0001f))
		{
			Vector2 scrollDelta = PrepareScrollDelta(rawPointerDelta, localPoint);
			if (!(scrollDelta.sqrMagnitude < 0.0001f))
			{
				ApplyContentScrollDelta(scrollDelta);
			}
		}
	}

	public void SetScrollView(LScrollView scrollView)
	{
		m_ScrollView = scrollView;
		CacheFixedBoundsInViewport();
	}

	public void SetScrollControlBounds(RectTransform scrollControlBounds)
	{
		m_ScrollControlBounds = scrollControlBounds;
		CacheFixedBoundsInViewport();
	}

	public void SetScrollSensitivity(float scrollSensitivity)
	{
		m_ScrollSensitivity = Mathf.Max(0f, scrollSensitivity);
	}

	public void SetPageName(string pageName)
	{
		m_PageName = pageName;
	}

	public void RefreshBoundsCache()
	{
		CacheFixedBoundsInViewport();
	}

	private void CacheFixedBoundsInViewport()
	{
		m_HasFixedBoundsInViewport = false;
		if (m_ScrollView == null)
		{
			return;
		}
		RectTransform viewport = m_ScrollView.viewport;
		if (viewport == null)
		{
			return;
		}
		m_ViewportCanvasCamera = GetCanvasCamera(viewport);
		((m_ScrollControlBounds != null) ? m_ScrollControlBounds : viewport).GetWorldCorners(m_WorldCorners);
		Vector2 lhs = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
		Vector2 lhs2 = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
		for (int i = 0; i < m_WorldCorners.Length; i++)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(m_ViewportCanvasCamera, m_WorldCorners[i]);
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screenPoint, m_ViewportCanvasCamera, out var localPoint))
			{
				return;
			}
			lhs = Vector2.Min(lhs, localPoint);
			lhs2 = Vector2.Max(lhs2, localPoint);
		}
		m_FixedBoundsInViewportLocal = Rect.MinMaxRect(lhs.x, lhs.y, lhs2.x, lhs2.y);
		m_HasFixedBoundsInViewport = m_FixedBoundsInViewportLocal.width > 0f && m_FixedBoundsInViewportLocal.height > 0f;
	}

	private void ApplyContentScrollDelta(Vector2 scrollDelta)
	{
		RectTransform content = m_ScrollView.content;
		if (!(content == null))
		{
			content.anchoredPosition += scrollDelta;
			InvokeScrollRectMethod(ref s_UpdateBoundsMethod, "UpdateBounds");
			m_ScrollView.velocity = Vector2.zero;
		}
	}

	private void InvokeScrollRectMethod(ref MethodInfo cachedMethod, string methodName)
	{
		if (cachedMethod == null)
		{
			cachedMethod = typeof(ScrollRect).GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		cachedMethod?.Invoke(m_ScrollView, null);
	}

	private bool IsInRequiredGamepadArea()
	{
		string text = ResolvePageName();
		if (string.IsNullOrEmpty(text))
		{
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState)
			{
				return pageAreaState.areaName == m_RequiredAreaName;
			}
			return false;
		}
		return UIPageAreaStateMachine.instance.IsCurrentArea(text, m_RequiredAreaName);
	}

	private string ResolvePageName()
	{
		if (!string.IsNullOrEmpty(m_PageName))
		{
			return m_PageName;
		}
		UINavigationBinding componentInParent = GetComponentInParent<UINavigationBinding>();
		if (componentInParent != null && !string.IsNullOrEmpty(componentInParent.runtimePageName))
		{
			return componentInParent.runtimePageName;
		}
		UIInputActionBinding componentInParent2 = GetComponentInParent<UIInputActionBinding>();
		if (componentInParent2 != null && !string.IsNullOrEmpty(componentInParent2.runtimePageName))
		{
			return componentInParent2.runtimePageName;
		}
		return null;
	}

	private bool TryGetCursorViewportLocalPoint(Vector2 screenPos, out Vector2 localPoint)
	{
		localPoint = default;
		RectTransform viewport = m_ScrollView.viewport;
		if (viewport == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screenPos, m_ViewportCanvasCamera, out localPoint);
	}

	private static Camera GetCanvasCamera(RectTransform rectTransform)
	{
		Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
		if (!(componentInParent != null) || componentInParent.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return componentInParent.worldCamera;
	}

	private Vector2 PrepareScrollDelta(Vector2 rawPointerDelta, Vector2 viewportLocalPoint)
	{
		Vector2 result = -rawPointerDelta * m_ScrollSensitivity;
		if (!m_ScrollView.vertical)
		{
			result.y = 0f;
		}
		if (!m_ScrollView.horizontal)
		{
			result.x = 0f;
		}
		if (!m_HasFixedBoundsInViewport)
		{
			return result;
		}
		Rect fixedBoundsInViewportLocal = m_FixedBoundsInViewportLocal;
		float boundsEdgeThreshold = m_BoundsEdgeThreshold;
		if (viewportLocalPoint.y >= fixedBoundsInViewportLocal.yMax - boundsEdgeThreshold && rawPointerDelta.y > 0f)
		{
			result.y = 0f;
		}
		if (viewportLocalPoint.y <= fixedBoundsInViewportLocal.yMin + boundsEdgeThreshold && rawPointerDelta.y < 0f)
		{
			result.y = 0f;
		}
		if (viewportLocalPoint.x >= fixedBoundsInViewportLocal.xMax - boundsEdgeThreshold && rawPointerDelta.x > 0f)
		{
			result.x = 0f;
		}
		if (viewportLocalPoint.x <= fixedBoundsInViewportLocal.xMin + boundsEdgeThreshold && rawPointerDelta.x < 0f)
		{
			result.x = 0f;
		}
		return result;
	}
}
