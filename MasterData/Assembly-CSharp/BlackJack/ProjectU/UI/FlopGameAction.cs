using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public abstract class FlopGameAction
{
	public ParamContent m_param = new ParamContent();

	protected int m_id;

	protected Action m_actionOnEnd;

	protected bool m_isStart;

	protected Timer m_timer = new Timer();

	public bool IsHandling => m_isStart;

	public void Start(Action p1)
	{
		if (m_isStart)
		{
			Debug.LogWarning("Cannot Start Clip Started");
			return;
		}
		m_isStart = true;
		m_actionOnEnd = p1;
		OnStart();
	}

	public void End()
	{
		if (!m_isStart)
		{
			Debug.LogWarning(" action is not start !!!");
			return;
		}
		m_isStart = false;
		OnEnd();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	public void Tick(float p1)
	{
		if (m_isStart)
		{
			OnTick(p1);
		}
		if (m_timer.isActive)
		{
			m_timer.Tick(p1);
		}
	}

	protected virtual void RegisterListener()
	{
	}

	protected virtual void UnRegisterListener()
	{
	}

	protected void StartTimer(float p1, Action p2)
	{
		m_timer.Start(p1, p2);
	}

	public void SetParams(Dictionary<string, object> p1)
	{
		if (p1 != null)
		{
			m_param.SetParams(p1);
		}
	}

	public void SetParam(string p1, object p2)
	{
		m_param.SetParam(p1, p2);
	}

	public T GetClassParam<T>(string p1) where T : class
	{
		return m_param.GetClassParam<T>(p1);
	}

	public T GetStructParam<T>(string p1) where T : struct
	{
		return m_param.GetStructParam<T>(p1);
	}

	public virtual void OnRelease()
	{
	}

	protected virtual void OnTick(float p1)
	{
	}

	protected virtual void OnAbort()
	{
	}

	protected virtual void OnStart()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		RegisterListener();
	}

	protected virtual void OnEnd()
	{
		LockUITask.HideLockUI();
		UnRegisterListener();
	}
}
