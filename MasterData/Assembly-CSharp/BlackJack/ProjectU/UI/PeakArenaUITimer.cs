using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaUITimer : MonoBehaviour
{
	private float m_timer;

	private bool m_isTimerEnable;

	private Action m_timeoutCallback;

	public void StartHideTimer(float _1)
	{
		StartTimer(_1, OnDisable);
	}

	public void StartTimer(float _1, Action _1)
	{
		m_isTimerEnable = true;
		m_timer = _1;
		m_timeoutCallback = _1;
	}

	public void DisableTimer()
	{
		m_isTimerEnable = false;
		m_timeoutCallback = null;
	}

	private void Update()
	{
		if (m_isTimerEnable)
		{
			m_timer -= Time.deltaTime;
			if (m_timer <= 0f)
			{
				OnTimeOut();
			}
		}
	}

	private void OnDisable()
	{
		m_isTimerEnable = false;
		gameObject.SetActive(value: false);
	}

	private void OnTimeOut()
	{
		m_isTimerEnable = false;
		if (m_timeoutCallback != null)
		{
			Action timeoutCallback = m_timeoutCallback;
			m_timeoutCallback = null;
			timeoutCallback();
		}
	}
}
