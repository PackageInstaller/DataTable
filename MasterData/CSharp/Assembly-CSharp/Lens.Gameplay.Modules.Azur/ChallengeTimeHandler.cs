using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

internal class ChallengeTimeHandler
{
	internal Action Changed;

	private Action m_EndCb;

	private int m_TickTimerId;

	private bool m_WaitingStartAnimation;

	public TimeLimitInitData InitData { get; private set; }

	public float TimeLast { get; private set; }

	public bool IsShow { get; private set; }

	public bool Running { get; private set; }

	public uint Version { get; private set; }

	public bool NeedsStartPresentation { get; private set; }

	internal void ResetForReuse()
	{
		Changed = null;
		Stop(immediate: true);
		InitData = default;
		TimeLast = 0f;
	}

	public void Start(TimeLimitInitData initData, bool autoRun, Action endCallback = null)
	{
		Stop(immediate: true);
		uint version = Version + 1;
		Version = version;
		InitData = initData;
		TimeLast = initData.TimeLimit;
		m_EndCb = endCallback;
		IsShow = true;
		Running = autoRun;
		m_WaitingStartAnimation = initData.updateAfterStartAnim;
		NeedsStartPresentation = true;
		StartAutoTick();
		Changed?.Invoke();
	}

	public void StartAutoTick()
	{
		if (Running && !m_WaitingStartAnimation && m_TickTimerId == 0 && (!InitData.manuelUpdate || InitData.updateAfterStartAnim))
		{
			m_TickTimerId = AzurWorld.Instance.worldTimer.Repeat(Tick, 0.5f);
		}
	}

	public void StartTickAfterStartAnim()
	{
		NeedsStartPresentation = false;
		m_WaitingStartAnimation = false;
		StartAutoTick();
	}

	public void Stop(bool immediate = false)
	{
		if (m_TickTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TickTimerId);
		}
		m_TickTimerId = 0;
		IsShow = false;
		Running = false;
		m_WaitingStartAnimation = false;
		NeedsStartPresentation = false;
		m_EndCb = null;
		Changed?.Invoke();
	}

	public void Suspend()
	{
		Running = false;
		if (m_TickTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TickTimerId);
		}
		m_TickTimerId = 0;
		Changed?.Invoke();
	}

	public void Resume()
	{
		if (IsShow)
		{
			Running = true;
			StartAutoTick();
			Changed?.Invoke();
		}
	}

	public void Tick(float deltaTime)
	{
		if (Running && !m_WaitingStartAnimation)
		{
			TimeLast = Mathf.Clamp(TimeLast - deltaTime, 0f, InitData.TimeLimit);
			if (TimeLast > 0f)
			{
				Changed?.Invoke();
				return;
			}
			Action endCb = m_EndCb;
			Stop();
			endCb?.Invoke();
		}
	}
}
