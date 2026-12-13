using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace BlackJack.ProjectU.UI;

public class LongPressButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	private bool m_isPointerDown;

	private bool m_isPointerInside;

	private bool m_isLongPressTriggered;

	private float m_timeFromPressStarted;

	private float m_timeFromLastPressingTrigger;

	public float m_longPressThreshhold = 0.5f;

	public float m_longPressingTriggerTimeGap = 0.1f;

	public readonly UnityEvent onClick = new UnityEvent();

	public readonly UnityEvent onLongPressStart = new UnityEvent();

	public readonly UnityEvent onLongPressing = new UnityEvent();

	public readonly UnityEvent onLongPressEnd = new UnityEvent();

	private void Update()
	{
		if (!m_isPointerDown)
		{
			return;
		}
		if (m_isLongPressTriggered)
		{
			m_timeFromLastPressingTrigger += Time.unscaledDeltaTime;
			if (m_timeFromLastPressingTrigger >= m_longPressingTriggerTimeGap)
			{
				m_timeFromLastPressingTrigger = 0f;
				if (m_isPointerInside)
				{
					onLongPressing.Invoke();
				}
			}
		}
		else
		{
			m_timeFromPressStarted += Time.unscaledDeltaTime;
			if (m_timeFromPressStarted >= m_longPressThreshhold)
			{
				m_isLongPressTriggered = true;
				m_timeFromLastPressingTrigger = 0f;
				onLongPressStart.Invoke();
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			OnPointerUp(null);
		}
	}

	private void OnApplicationFocus(bool _1)
	{
		if (!_1)
		{
			OnPressEnd();
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		m_isPointerDown = true;
		m_isLongPressTriggered = false;
		m_timeFromPressStarted = 0f;
		m_timeFromLastPressingTrigger = 0f;
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (m_isPointerDown)
		{
			m_isPointerDown = false;
			if (m_isLongPressTriggered)
			{
				OnPressEnd();
			}
			else
			{
				onClick.Invoke();
			}
		}
	}

	private void OnPressEnd()
	{
		m_isPointerDown = false;
		if (m_isLongPressTriggered)
		{
			m_isLongPressTriggered = false;
			onLongPressEnd.Invoke();
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
	}

	public void OnPointerEnter(PointerEventData _1)
	{
		m_isPointerInside = true;
	}

	public void OnPointerExit(PointerEventData _1)
	{
		m_isPointerInside = false;
	}
}
