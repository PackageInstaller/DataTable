using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class LevelLongPressUIController : UIControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
{
	public bool m_isPointDown;

	private float m_delay;

	private float m_lastInvokeTime;

	public float Interval { private get; set; }

	public float Delay { private get; set; }

	public event Action<LevelLongPressUIController> EventOnItemPointUp;

	public event Action<LevelLongPressUIController> EventOnLongPress;

	public void Init()
	{
		Interval = 0.5f;
		Delay = 0.5f;
	}

	public void OnPointerDown(PointerEventData p1)
	{
		m_isPointDown = true;
		m_lastInvokeTime = Time.time;
	}

	public void OnPointerUp(PointerEventData p1)
	{
		m_isPointDown = false;
		if (EventOnItemPointUp != null)
		{
			EventOnItemPointUp(this);
		}
	}

	private void Update()
	{
		if (m_isPointDown && !((m_delay -= Time.deltaTime) > 0f) && Time.time - m_lastInvokeTime > Interval)
		{
			if (EventOnLongPress != null)
			{
				EventOnLongPress(this);
			}
			m_lastInvokeTime = Time.time;
		}
	}
}
