using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ActiveTriggerController : MonoBehaviour
{
	[Serializable]
	public struct ActiveConfig
	{
		public string tag;

		public float startTime;

		public float duration;

		public GameObject go;
	}

	[Serializable]
	public struct TriggerConfig
	{
		public string tag;

		public int id;

		public float triggerTime;
	}

	[Serializable]
	public struct ReadyConfig
	{
		public string tag;

		public float readyTime;

		public ActiveTriggerController ctrl;
	}

	[SerializeField]
	private List<ActiveConfig> m_activeList = new List<ActiveConfig>();

	[SerializeField]
	private List<TriggerConfig> m_triggerList = new List<TriggerConfig>();

	[SerializeField]
	private List<ReadyConfig> m_readyList = new List<ReadyConfig>();

	private bool m_isPlaying;

	private float m_time;

	private float m_preTime;

	private float m_lastTime;

	private Action m_actionOnEnd;

	private Action<int> m_actionOnTrigger;

	[NonSerialized]
	public bool autoTick = true;

	public bool isPlaying => m_isPlaying;

	public void Ready()
	{
		Ready(0f);
	}

	public void Ready(float _1)
	{
		m_time = _1;
		m_isPlaying = false;
		TickInternal();
	}

	public void Play(Action<int> _1, Action _1, bool _1 = false)
	{
		Play(0f, _1, _1);
	}

	public void Play(float _1, Action<int> _1, Action _1, bool _1 = false)
	{
		m_time = _1;
		m_preTime = m_time;
		m_actionOnEnd = _1;
		m_actionOnTrigger = _1;
		m_isPlaying = true;
		CalcLastTime();
		foreach (ActiveConfig active in m_activeList)
		{
			active.go.SetActiveSafely(_1: false);
		}
		foreach (ReadyConfig ready in m_readyList)
		{
			ready.ctrl.SetActiveSafely(_1: false);
		}
		if (_1)
		{
			while (m_isPlaying)
			{
				TickInternal();
			}
		}
		else
		{
			TickInternal();
		}
	}

	public void Pause()
	{
		m_isPlaying = false;
	}

	public void Resume()
	{
		m_isPlaying = true;
	}

	public void Tick(float _1)
	{
		if (m_isPlaying)
		{
			m_preTime = m_time;
			m_time += _1;
			TickInternal();
		}
	}

	private void Update()
	{
		if (autoTick)
		{
			Tick(Time.deltaTime);
		}
	}

	private void TickInternal()
	{
		foreach (ActiveConfig active in m_activeList)
		{
			if (!m_isPlaying)
			{
				active.go.SetActiveSafely(active.startTime < 0f);
				continue;
			}
			float num = Mathf.Max(active.startTime, 0f);
			if (m_time >= num)
			{
				if (active.duration < 0f)
				{
					active.go.SetActiveSafely(_1: true);
				}
				else if (m_time < num + active.duration)
				{
					active.go.SetActiveSafely(_1: true);
				}
				else
				{
					active.go.SetActiveSafely(_1: false);
				}
			}
			else
			{
				active.go.SetActiveSafely(_1: false);
			}
		}
		foreach (ReadyConfig ready in m_readyList)
		{
			if (!(ready.ctrl == null) && ((IsFloatEqual(m_time, m_preTime) && IsFloatEqual(m_time, ready.readyTime)) || (m_time >= ready.readyTime && m_preTime < ready.readyTime)))
			{
				ready.ctrl.SetActiveSafely(_1: true);
				ready.ctrl.Ready();
			}
		}
		if (!m_isPlaying)
		{
			return;
		}
		foreach (TriggerConfig trigger in m_triggerList)
		{
			if (((IsFloatEqual(m_time, m_preTime) && IsFloatEqual(m_time, trigger.triggerTime)) || (m_time >= trigger.triggerTime && m_preTime < trigger.triggerTime)) && m_actionOnTrigger != null)
			{
				m_actionOnTrigger(trigger.id);
			}
		}
		if (m_time >= m_lastTime)
		{
			m_isPlaying = false;
			if (m_actionOnEnd != null)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd();
			}
		}
	}

	private void CalcLastTime()
	{
		m_lastTime = 0f;
		foreach (ActiveConfig active in m_activeList)
		{
			m_lastTime = Math.Max(m_lastTime, active.startTime + Mathf.Max(0f, active.duration));
		}
		foreach (TriggerConfig trigger in m_triggerList)
		{
			m_lastTime = Math.Max(m_lastTime, trigger.triggerTime);
		}
		foreach (ReadyConfig ready in m_readyList)
		{
			m_lastTime = Math.Max(m_lastTime, ready.readyTime);
		}
	}

	private bool IsFloatEqual(float _1, float _1)
	{
		return (double)Mathf.Abs(_1 - _1) < 0.0001;
	}
}
