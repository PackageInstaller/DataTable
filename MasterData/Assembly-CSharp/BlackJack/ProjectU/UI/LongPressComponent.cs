using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class LongPressComponent : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	private bool hasInvokeLongPressEvent;

	private bool IsNeedEventOnLongPressLoop;

	private bool m_isPointDown;

	private float m_lastInvokeTime;

	private float m_delay;

	public float Interval { private get; set; }

	public float Delay { private get; set; }

	private event Action EventOnLongPress;

	private event Action EventOnPointDown;

	private event Action EventOnPointUp;

	public void SetBasicParam(float p1 = 1f, float p2 = 0.3f, Action p3 = null, Action p4 = null, Action p5 = null, bool p6 = true)
	{
		Interval = p2;
		Delay = p1;
		EventOnLongPress = p3;
		EventOnPointDown = p4;
		EventOnPointUp = p5;
		IsNeedEventOnLongPressLoop = p6;
	}

	private void Update()
	{
		if (m_isPointDown && !((m_delay -= Time.unscaledDeltaTime) > 0f) && Time.time - m_lastInvokeTime > Interval && EventOnLongPress != null && !hasInvokeLongPressEvent)
		{
			EventOnLongPress();
			m_lastInvokeTime = Time.time;
			if (!IsNeedEventOnLongPressLoop)
			{
				hasInvokeLongPressEvent = true;
			}
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		hasInvokeLongPressEvent = false;
		m_isPointDown = true;
		m_delay = Delay;
		if (EventOnPointDown != null)
		{
			EventOnPointDown();
		}
	}

	public void OnPointerUp(PointerEventData p1)
	{
		m_isPointDown = false;
		if (EventOnPointUp != null)
		{
			EventOnPointUp();
		}
	}

	public void OnPointerExit(PointerEventData p1)
	{
		m_isPointDown = false;
	}
}
