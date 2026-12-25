using System;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class CrosswordDragCtrl : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	private bool m_isLocked;

	private Camera m_canvasCamera;

	private Vector2 m_tempScreenPosition;

	private bool m_isDisableUpdate;

	private bool m_isPointDown;

	private Vector3 m_pointDownPos;

	private bool m_isCheckDragState;

	private bool m_isDrag4Formation;

	private int m_pointerId = int.MaxValue;

	public event Action EventOnDragBegin;

	public event Action<Vector2> EventOnDraging;

	public event Action<Vector2> EventOnDragEnd;

	public event Action EventOnClick;

	public void InitDragEvent(Action p1, Action<Vector2> p2, Action<Vector2> p3, Action p4)
	{
		EventOnDragBegin = null;
		EventOnDraging = null;
		EventOnDragEnd = null;
		EventOnClick = null;
		EventOnDragBegin += p1;
		EventOnDraging += p2;
		EventOnDragEnd += p3;
		EventOnClick += p4;
	}

	protected void OnApplicationFocus(bool p1)
	{
		if (!p1 && !m_isDisableUpdate)
		{
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(m_tempScreenPosition);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	protected void Update()
	{
		if (!m_isDisableUpdate && m_isPointDown)
		{
			if (m_isCheckDragState && (double)(GetCurrentTouchPosition() - m_pointDownPos).magnitude >= (double)Screen.width * 0.01)
			{
				OnDragBegin(GetCurrentTouchPosition());
				m_isDrag4Formation = true;
				m_isCheckDragState = false;
			}
			if (m_isDrag4Formation)
			{
				OnDrag(GetCurrentTouchPosition());
			}
		}
	}

	private Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}

	private void OnDragBegin(Vector3 p1)
	{
		if (!m_isLocked)
		{
			if (EventOnDragBegin != null)
			{
				EventOnDragBegin();
			}
			AudioPlayUtility.PlaySoundIndependently("UI_Combat_SpiritItem_PickUp");
		}
	}

	private void OnDrag(Vector3 p1)
	{
		if (!m_isLocked)
		{
			m_tempScreenPosition = p1;
			if (EventOnDraging != null)
			{
				EventOnDraging(p1);
			}
		}
	}

	private void OnDragEnd(Vector3 p1)
	{
		if (!m_isLocked && EventOnDragEnd != null)
		{
			EventOnDragEnd(p1);
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		if (p1 != null && (m_pointerId == int.MaxValue || m_pointerId == p1.pointerId))
		{
			m_pointerId = p1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_isDrag4Formation = false;
			m_pointDownPos = p1.position;
			EventSystem.current.pixelDragThreshold = 10000;
		}
	}

	public void OnPointerUp(PointerEventData p1)
	{
		if (p1 != null && m_pointerId == p1.pointerId)
		{
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(p1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick();
		}
	}
}
