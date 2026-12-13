using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SmoothChangeHandlerContainer : MonoBehaviour
{
	public List<SmoothChangeHandlerBase> m_handlerList;

	public float m_progress;

	public float m_duration = 2f;

	private float m_origin;

	private float m_target;

	private bool m_isRunning;

	private float m_curTime;

	private void LateUpdate()
	{
		if (m_isRunning)
		{
			m_curTime += Time.deltaTime;
			if (m_duration > 0f && m_curTime < m_duration)
			{
				SetProgress(Mathf.Lerp(m_origin, m_target, m_curTime / m_duration));
				return;
			}
			m_isRunning = false;
			SetProgress(m_target);
		}
	}

	public void ChangeTo(float _1, float _1, float _1)
	{
		m_isRunning = true;
		m_origin = _1;
		m_target = _1;
		m_duration = _1;
		m_curTime = 0f;
	}

	private void SetProgress(float _1)
	{
		m_progress = _1;
		foreach (SmoothChangeHandlerBase handler in m_handlerList)
		{
			handler.SetProgress(_1);
		}
	}
}
