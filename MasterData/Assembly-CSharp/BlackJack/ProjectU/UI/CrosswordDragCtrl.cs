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

	public void InitDragEvent(Action _1, Action<Vector2> _1, Action<Vector2> _1, Action _1)
	{
		EventOnDragBegin = null;
		EventOnDraging = null;
		EventOnDragEnd = null;
		EventOnClick = null;
		EventOnDragBegin += _1;
		EventOnDraging += _1;
		EventOnDragEnd += _1;
		EventOnClick += _1;
	}

	protected void OnApplicationFocus(bool _1)
	{
		if (!_1 && !m_isDisableUpdate)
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
		if (Input.touchCount == 1)
		{
			return Input.GetTouch(0).position;
		}
		return m_pointDownPos;
	}

	private void OnDragBegin(Vector3 _1)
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

	private void OnDrag(Vector3 _1)
	{
		if (!m_isLocked)
		{
			m_tempScreenPosition = _1;
			if (EventOnDraging != null)
			{
				EventOnDraging(_1);
			}
		}
	}

	private void OnDragEnd(Vector3 _1)
	{
		if (!m_isLocked && EventOnDragEnd != null)
		{
			EventOnDragEnd(_1);
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (_1 != null && (m_pointerId == int.MaxValue || m_pointerId == _1.pointerId))
		{
			m_pointerId = _1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_isDrag4Formation = false;
			m_pointDownPos = _1.position;
			EventSystem.current.pixelDragThreshold = 10000;
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (_1 != null && m_pointerId == _1.pointerId)
		{
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(_1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick();
		}
	}
}
