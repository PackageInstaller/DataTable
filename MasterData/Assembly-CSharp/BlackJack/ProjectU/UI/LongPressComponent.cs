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

	public void SetBasicParam(float _1 = 1f, float _1 = 0.3f, Action _1 = null, Action _1 = null, Action _1 = null, bool _1 = true)
	{
		Interval = _1;
		Delay = _1;
		EventOnLongPress = _1;
		EventOnPointDown = _1;
		EventOnPointUp = _1;
		IsNeedEventOnLongPressLoop = _1;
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

	public void OnPointerDown(PointerEventData _1)
	{
		hasInvokeLongPressEvent = false;
		m_isPointDown = true;
		m_delay = Delay;
		if (EventOnPointDown != null)
		{
			EventOnPointDown();
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		m_isPointDown = false;
		if (EventOnPointUp != null)
		{
			EventOnPointUp();
		}
	}

	public void OnPointerExit(PointerEventData _1)
	{
		m_isPointDown = false;
	}
}
