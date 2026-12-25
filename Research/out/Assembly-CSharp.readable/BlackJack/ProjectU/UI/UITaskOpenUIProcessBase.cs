using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class UITaskOpenUIProcessBase : UIProcess
{
	private readonly Type m_targetTaskType;

	private readonly Action m_startTargetTask;

	private bool m_isProcessEnded;

	protected UITaskOpenUIProcessBase(Type p1, Action p2, ProcessExecMode p3)
		: base(p3)
	{
		m_targetTaskType = p1;
		m_startTargetTask = p2;
	}

	protected bool IsValid()
	{
		if (m_targetTaskType != null && m_startTargetTask != null)
		{
			return true;
		}
		Debug.LogError("[UITaskOpenUIProcess] invalid target task open params.");
		return false;
	}

	protected UITask FindTargetTask()
	{
		if (m_targetTaskType == null)
		{
			return null;
		}
		return UIManager.Instance.FindUITaskWithName(m_targetTaskType.Name, p2: false) as UITask;
	}

	protected bool TryStartTargetTask(out UITask p1)
	{
		p1 = null;
		if (!IsValid())
		{
			return false;
		}
		try
		{
			m_startTargetTask();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			return false;
		}
		p1 = FindTargetTask();
		return IsTargetRunning(p1);
	}

	protected static bool IsTargetRunning(UITask p1)
	{
		if (p1 != null)
		{
			return p1.State == Task.TaskState.Running;
		}
		return false;
	}

	protected static bool TryAppendAllResReadyCallback(UITask p1, Action p2)
	{
		if (p1 == null || p1.State == Task.TaskState.Stopped || p2 == null)
		{
			return false;
		}
		p1.AppendAllResReadyRedirectCallback(p2);
		return true;
	}

	protected static bool TryAppendPipeLineEndCallback(UITask p1, Action<bool> p2)
	{
		if (p1 == null || p1.State == Task.TaskState.Stopped || p2 == null)
		{
			return false;
		}
		p1.AppendPipeLineEndCallback(p2);
		return true;
	}

	protected void CompleteProcess(bool p1)
	{
		if (!m_isProcessEnded && m_state == UIProcessState.Started)
		{
			m_isProcessEnded = true;
			OnStop((!p1) ? StopOption.Cancel : StopOption.Complete);
		}
	}
}
