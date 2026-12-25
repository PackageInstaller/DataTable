using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class UIProcess
{
	public delegate void OnEnd(UIProcess p1, bool p2);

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

	protected UIProcess(ProcessExecMode p1)
	{
		m_processExecMode = p1;
	}

	public void AddChild(UIProcess p1)
	{
		if (p1 != null && m_state == UIProcessState.Init)
		{
			if (m_childList == null)
			{
				m_childList = new List<UIProcess>();
			}
			p1.m_onEnd = Delegate.Combine(p1.m_onEnd, new OnEnd(OnChildProcessEnd)) as OnEnd;
			m_childList.Add(p1);
		}
	}

	public void AddChild(params UIProcess[] p1)
	{
		if (m_state != UIProcessState.Init || p1 == null || p1.Length == 0)
		{
			return;
		}
		if (m_childList == null)
		{
			m_childList = new List<UIProcess>();
		}
		foreach (UIProcess uIProcess in p1)
		{
			if (uIProcess != null)
			{
				m_childList.Add(uIProcess);
			}
		}
	}

	public void Start(OnEnd p1 = null)
	{
		if (m_state == UIProcessState.Init)
		{
			m_state = UIProcessState.Started;
			m_onEnd = p1;
			OnStart();
		}
	}

	public void Stop(StopOption p1 = StopOption.Complete, bool p2 = false)
	{
		if (m_state != UIProcessState.Started)
		{
			return;
		}
		if (p2 && m_childList != null)
		{
			foreach (UIProcess child in m_childList)
			{
				child.Stop(p1);
			}
		}
		OnStop(p1);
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

	protected virtual void OnStop(StopOption p1)
	{
		if (p1 == StopOption.Complete)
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
			OnProcessEnd(p1: true);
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
		OnProcessEnd(p1: true);
	}

	protected virtual void OnCancel()
	{
		if (m_state != UIProcessState.Canceled)
		{
			m_state = UIProcessState.Canceled;
			OnProcessEnd(p1: false);
		}
	}

	protected void OnChildProcessEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			OnChildCompleted(p1);
		}
		else
		{
			OnChildCancel(p1);
		}
	}

	protected virtual void OnChildCompleted(UIProcess p1)
	{
		switch (m_processExecMode)
		{
		case ProcessExecMode.Serial:
			OnChildCompletedForSerialModeImpl(p1);
			break;
		case ProcessExecMode.Parallel:
			OnChildCompletedForParallelModeImpl(p1);
			break;
		}
	}

	protected void OnChildCompletedForSerialModeImpl(UIProcess p1)
	{
		if (m_childList != null && m_childList.Contains(p1) && m_state == UIProcessState.WaitChildCompleted)
		{
			int num = m_childList.IndexOf(p1);
			if (num == m_childList.Count - 1)
			{
				m_state = UIProcessState.Completed;
				OnProcessEnd(p1: true);
			}
			else
			{
				m_childList.get_Item(num + 1).Start(OnChildProcessEnd);
			}
		}
	}

	protected void OnChildCompletedForParallelModeImpl(UIProcess p1)
	{
		if (m_childList == null || !m_childList.Contains(p1) || m_state != UIProcessState.WaitChildCompleted)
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
			OnProcessEnd(p1: true);
		}
	}

	protected virtual void OnChildCancel(UIProcess p1)
	{
		m_state = UIProcessState.Canceled;
		OnProcessEnd(p1: false);
	}

	protected void OnProcessEnd(bool p1)
	{
		if (DebugOnEnd != null)
		{
			DebugOnEnd();
			DebugOnEnd = null;
		}
		if (m_onEnd != null)
		{
			m_onEnd(this, p1);
			m_onEnd = null;
		}
	}
}
