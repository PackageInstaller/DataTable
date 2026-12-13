using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class UIProcess
{
	public delegate void OnEnd(UIProcess _1, bool _1);

	public delegate void DebugOnEndFunc();

	public enum StopOption
	{
		Complete,
		Cancel
	}

	public enum UIProcessState
	{
		Init,
		Started,
		Canceled,
		WaitChildCompleted,
		Completed
	}

	public enum ProcessExecMode
	{
		Serial,
		Parallel
	}

	protected UIProcessState m_state;

	protected OnEnd m_onEnd;

	protected List<UIProcess> m_childList;

	protected ProcessExecMode m_processExecMode;

	public DebugOnEndFunc DebugOnEnd { get; set; }

	public UIProcessState State
	{
		get
		{
			return m_state;
		}
		set
		{
			m_state = value;
		}
	}

	protected UIProcess(ProcessExecMode _1)
	{
		m_processExecMode = _1;
	}

	public void AddChild(UIProcess _1)
	{
		if (_1 != null && m_state == UIProcessState.Init)
		{
			if (m_childList == null)
			{
				m_childList = new List<UIProcess>();
			}
			_1.m_onEnd = Delegate.Combine(_1.m_onEnd, new OnEnd(OnChildProcessEnd)) as OnEnd;
			m_childList.Add(_1);
		}
	}

	public void AddChild(params UIProcess[] _1)
	{
		if (m_state != UIProcessState.Init || _1 == null || _1.Length == 0)
		{
			return;
		}
		if (m_childList == null)
		{
			m_childList = new List<UIProcess>();
		}
		foreach (UIProcess uIProcess in _1)
		{
			if (uIProcess != null)
			{
				m_childList.Add(uIProcess);
			}
		}
	}

	public void Start(OnEnd _1 = null)
	{
		if (m_state == UIProcessState.Init)
		{
			m_state = UIProcessState.Started;
			m_onEnd = _1;
			OnStart();
		}
	}

	public void Stop(StopOption _1 = StopOption.Complete, bool _1 = false)
	{
		if (m_state != UIProcessState.Started)
		{
			return;
		}
		if (_1 && m_childList != null)
		{
			foreach (UIProcess child in m_childList)
			{
				child.Stop(_1);
			}
		}
		OnStop(_1);
	}

	public override string ToString()
	{
		return GetHashCode().ToString();
	}

	protected virtual void OnStart()
	{
		if (m_childList == null || m_processExecMode != ProcessExecMode.Parallel)
		{
			return;
		}
		foreach (UIProcess child in m_childList)
		{
			child.Start(OnChildProcessEnd);
		}
	}

	protected virtual void OnStop(StopOption _1)
	{
		if (_1 == StopOption.Complete)
		{
			OnComplete();
		}
		else
		{
			OnCancel();
		}
	}

	protected virtual void OnComplete()
	{
		switch (m_processExecMode)
		{
		case ProcessExecMode.Serial:
			OnCompleteForSerialModeImpl();
			break;
		case ProcessExecMode.Parallel:
			OnCompleteForParallelModeImpl();
			break;
		}
	}

	protected void OnCompleteForSerialModeImpl()
	{
		if (m_childList != null && m_childList.Count != 0)
		{
			m_state = UIProcessState.WaitChildCompleted;
			m_childList.get_Item(0).Start(OnChildProcessEnd);
		}
		else
		{
			m_state = UIProcessState.Completed;
			OnProcessEnd(_1: true);
		}
	}

	protected void OnCompleteForParallelModeImpl()
	{
		bool flag = false;
		if (m_childList != null && m_childList.Count != 0)
		{
			foreach (UIProcess child in m_childList)
			{
				if (child.State != UIProcessState.Completed)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_state = UIProcessState.WaitChildCompleted;
			return;
		}
		m_state = UIProcessState.Completed;
		OnProcessEnd(_1: true);
	}

	protected virtual void OnCancel()
	{
		if (m_state != UIProcessState.Canceled)
		{
			m_state = UIProcessState.Canceled;
			OnProcessEnd(_1: false);
		}
	}

	protected void OnChildProcessEnd(UIProcess _1, bool _1)
	{
		if (_1)
		{
			OnChildCompleted(_1);
		}
		else
		{
			OnChildCancel(_1);
		}
	}

	protected virtual void OnChildCompleted(UIProcess _1)
	{
		switch (m_processExecMode)
		{
		case ProcessExecMode.Serial:
			OnChildCompletedForSerialModeImpl(_1);
			break;
		case ProcessExecMode.Parallel:
			OnChildCompletedForParallelModeImpl(_1);
			break;
		}
	}

	protected void OnChildCompletedForSerialModeImpl(UIProcess _1)
	{
		if (m_childList != null && m_childList.Contains(_1) && m_state == UIProcessState.WaitChildCompleted)
		{
			int num = m_childList.IndexOf(_1);
			if (num == m_childList.Count - 1)
			{
				m_state = UIProcessState.Completed;
				OnProcessEnd(_1: true);
			}
			else
			{
				m_childList.get_Item(num + 1).Start(OnChildProcessEnd);
			}
		}
	}

	protected void OnChildCompletedForParallelModeImpl(UIProcess _1)
	{
		if (m_childList == null || !m_childList.Contains(_1) || m_state != UIProcessState.WaitChildCompleted)
		{
			return;
		}
		bool flag = false;
		foreach (UIProcess child in m_childList)
		{
			if (child.State != UIProcessState.Completed)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_state = UIProcessState.Completed;
			OnProcessEnd(_1: true);
		}
	}

	protected virtual void OnChildCancel(UIProcess _1)
	{
		m_state = UIProcessState.Canceled;
		OnProcessEnd(_1: false);
	}

	protected void OnProcessEnd(bool _1)
	{
		if (DebugOnEnd != null)
		{
			DebugOnEnd();
			DebugOnEnd = null;
		}
		if (m_onEnd != null)
		{
			m_onEnd(this, _1);
			m_onEnd = null;
		}
	}
}
