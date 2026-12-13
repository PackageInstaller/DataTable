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

	public void Start(Action _1)
	{
		if (m_isStart)
		{
			Debug.LogWarning("Cannot Start Clip Started");
			return;
		}
		m_isStart = true;
		m_actionOnEnd = _1;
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

	public void Tick(float _1)
	{
		if (m_isStart)
		{
			OnTick(_1);
		}
		if (m_timer.isActive)
		{
			m_timer.Tick(_1);
		}
	}

	protected virtual void RegisterListener()
	{
	}

	protected virtual void UnRegisterListener()
	{
	}

	protected void StartTimer(float _1, Action _1)
	{
		m_timer.Start(_1, _1);
	}

	public void SetParams(Dictionary<string, object> _1)
	{
		if (_1 != null)
		{
			m_param.SetParams(_1);
		}
	}

	public void SetParam(string _1, object _1)
	{
		m_param.SetParam(_1, _1);
	}

	public T GetClassParam<T>(string _1) where T : class
	{
		return m_param.GetClassParam<T>(_1);
	}

	public T GetStructParam<T>(string _1) where T : struct
	{
		return m_param.GetStructParam<T>(_1);
	}

	public virtual void OnRelease()
	{
	}

	protected virtual void OnTick(float _1)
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
