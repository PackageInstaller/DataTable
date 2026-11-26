using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class MiniGameUiChessboard : UIBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
{
	public Action<Vector2> OnPress;

	public Action<Vector2> OnPosition;

	public Action<Vector2> OnRelease;

	[Tooltip("按下后是否每帧都回调 OnPosition（不移动也会持续回调）")]
	public bool emitEveryFrame = true;

	private bool m_Pressing;

	private int m_PointerId = -1;

	private Vector2 m_LastLocalPos;

	private Graphic m_Graphic;

	private CanvasGroup m_CanvasGroup;

	private RectTransform m_RectTransform;

	protected override void Awake()
	{
		base.Awake();
		m_Graphic = GetComponent<Graphic>();
		m_CanvasGroup = GetComponent<CanvasGroup>();
		m_RectTransform = transform as RectTransform;
	}

	public void SetRaycastEnabled(bool enabled)
	{
		if (m_Graphic != null)
		{
			m_Graphic.raycastTarget = enabled;
		}
		if (m_CanvasGroup != null)
		{
			m_CanvasGroup.blocksRaycasts = enabled;
			m_CanvasGroup.interactable = enabled;
		}
		if (!enabled)
		{
			m_Pressing = false;
			m_PointerId = -1;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!m_Pressing && eventData.pointerId != -1 && (!(eventData.pointerPress != null) || eventData.button == PointerEventData.InputButton.Left || IsTouchPointer(eventData)))
		{
			m_Pressing = true;
			m_PointerId = eventData.pointerId;
			m_LastLocalPos = ScreenToLocalPoint(eventData.position, eventData.pressEventCamera);
			OnPress?.Invoke(m_LastLocalPos);
			OnPosition?.Invoke(m_LastLocalPos);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (m_Pressing && eventData.pointerId == m_PointerId)
		{
			m_LastLocalPos = ScreenToLocalPoint(eventData.position, eventData.pressEventCamera);
			OnPosition?.Invoke(m_LastLocalPos);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (m_Pressing && eventData.pointerId == m_PointerId)
		{
			m_Pressing = false;
			m_LastLocalPos = ScreenToLocalPoint(eventData.position, eventData.pressEventCamera);
			OnRelease?.Invoke(m_LastLocalPos);
		}
	}

	private Vector2 GetCurrentPointerScreenPosition()
	{
		if (Input.touchSupported && m_PointerId >= 0)
		{
			for (int i = 0; i < Input.touches.Length; i++)
			{
				Touch touch = Input.touches[i];
				if (touch.fingerId == m_PointerId)
				{
					return touch.position;
				}
			}
		}
		return Input.mousePosition;
	}

	private Vector2 ScreenToLocalPoint(Vector2 screenPos, Camera eventCam)
	{
		if (m_RectTransform == null)
		{
			return Vector2.zero;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_RectTransform, screenPos, eventCam, out var localPoint);
		return localPoint;
	}

	private bool IsTouchPointer(PointerEventData eventData)
	{
		if (!Input.touchSupported)
		{
			return false;
		}
		for (int i = 0; i < Input.touches.Length; i++)
		{
			if (Input.touches[i].fingerId == eventData.pointerId)
			{
				return true;
			}
		}
		return false;
	}
}
