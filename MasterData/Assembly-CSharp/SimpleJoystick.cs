using System;
using System.Collections.Generic;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Guide;
using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleJoystick : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerClickHandler
{
	public RectTransform m_joyStickRoot;

	public RectTransform m_joyStickCenter;

	public bool m_isStaticRoot;

	private Camera m_uiCamera;

	private float m_radius;

	private bool m_isDragging;

	private bool m_isDragByKeyboard;

	private readonly List<RaycastResult> m_tempRaycastResults = new List<RaycastResult>(4);

	public event Action<Vector2> EventOnDrag;

	public event Action EventOnDragBegin;

	public event Action EventOnDragEnd;

	public void Awake()
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			m_uiCamera = componentInParent.worldCamera;
		}
		m_radius = m_joyStickRoot.rect.width / 2f;
	}

	public void Update()
	{
		if (m_isDragging)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		if (!Singleton<GuideManager>.Instance.isGuiding)
		{
			if (Input.GetKey(KeyCode.A))
			{
				num += -1;
			}
			if (Input.GetKey(KeyCode.D))
			{
				num++;
			}
			if (Input.GetKey(KeyCode.S))
			{
				num2 += -1;
			}
			if (Input.GetKey(KeyCode.W))
			{
				num2++;
			}
		}
		if (num != 0 || num2 != 0)
		{
			if (!m_isDragByKeyboard)
			{
				OnBeginKeyboardDrag();
			}
			OnKeyboardDrag(new Vector2((float)num * 1f, (float)num2 * 1f));
		}
		else if (m_isDragByKeyboard)
		{
			OnEndKeyboardDrag();
		}
	}

	public void Initialize()
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			m_uiCamera = componentInParent.worldCamera;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDragging)
		{
			PassClickEvent(_1, ExecuteEvents.pointerClickHandler);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (!m_isStaticRoot)
		{
			Vector2 uIPosition = GetUIPosition(m_joyStickRoot.parent as RectTransform, _1.pressPosition);
			m_joyStickRoot.anchoredPosition = uIPosition;
		}
		m_isDragging = true;
		m_isDragByKeyboard = false;
		if (EventOnDragBegin != null)
		{
			EventOnDragBegin();
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		Vector2 uIPosition = GetUIPosition(m_joyStickRoot, _1.position);
		Vector2 normalized = uIPosition.normalized;
		Vector2 anchoredPosition = ((uIPosition.sqrMagnitude > m_radius * m_radius) ? (normalized * m_radius) : uIPosition);
		m_joyStickCenter.anchoredPosition = anchoredPosition;
		if (EventOnDrag != null)
		{
			EventOnDrag(new Vector2(anchoredPosition.x / m_radius, anchoredPosition.y / m_radius));
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		m_isDragging = false;
		if (EventOnDragEnd != null)
		{
			EventOnDragEnd();
		}
		m_joyStickCenter.anchoredPosition = Vector2.zero;
	}

	public void OnBeginKeyboardDrag()
	{
		m_isDragByKeyboard = true;
		if (EventOnDragBegin != null)
		{
			EventOnDragBegin();
		}
	}

	public void OnKeyboardDrag(Vector2 _1)
	{
		Vector2 normalized = _1.normalized;
		Vector2 anchoredPosition = normalized * m_radius;
		m_joyStickCenter.anchoredPosition = anchoredPosition;
		if (EventOnDrag != null)
		{
			EventOnDrag(new Vector2(normalized.x, normalized.y));
		}
	}

	public void OnEndKeyboardDrag()
	{
		m_isDragByKeyboard = false;
		if (EventOnDragEnd != null)
		{
			EventOnDragEnd();
		}
		m_joyStickCenter.anchoredPosition = Vector2.zero;
	}

	public void ResetPosition()
	{
		m_joyStickCenter.anchoredPosition = Vector2.zero;
	}

	private Vector2 GetUIPosition(RectTransform _1, Vector2 _1)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1, _1, m_uiCamera, out var localPoint);
		return localPoint;
	}

	public void PassClickEvent(PointerEventData _1, ExecuteEvents.EventFunction<IPointerClickHandler> _1)
	{
		if (EventSystem.current == null)
		{
			return;
		}
		m_tempRaycastResults.Clear();
		EventSystem.current.RaycastAll(_1, m_tempRaycastResults);
		GameObject gameObject = _1.pointerCurrentRaycast.gameObject;
		foreach (RaycastResult tempRaycastResult in m_tempRaycastResults)
		{
			if (gameObject != tempRaycastResult.gameObject && !tempRaycastResult.gameObject.transform.IsChildOf(base.gameObject.transform))
			{
				ExecuteEvents.ExecuteHierarchy(tempRaycastResult.gameObject, _1, _1);
				break;
			}
		}
	}
}
