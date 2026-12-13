using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class UITaskOpenUIProcessBase : UIProcess
{
	private readonly Type m_targetTaskType;

	private readonly Action m_startTargetTask;

	private bool m_isProcessEnded;

	protected UITaskOpenUIProcessBase(Type _1, Action _1, ProcessExecMode _1)
		: base(_1)
	{
		m_targetTaskType = _1;
		m_startTargetTask = _1;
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
		return UIManager.Instance.FindUITaskWithName(m_targetTaskType.Name, _1: false) as UITask;
	}

	protected bool TryStartTargetTask(out UITask _1)
	{
		_1 = null;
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
		_1 = FindTargetTask();
		return IsTargetRunning(_1);
	}

	protected static bool IsTargetRunning(UITask _1)
	{
		if (_1 != null)
		{
			return _1.State == Task.TaskState.Running;
		}
		return false;
	}

	protected static bool TryAppendAllResReadyCallback(UITask _1, Action _1)
	{
		if (_1 == null || _1.State == Task.TaskState.Stopped || _1 == null)
		{
			return false;
		}
		_1.AppendAllResReadyRedirectCallback(_1);
		return true;
	}

	protected static bool TryAppendPipeLineEndCallback(UITask _1, Action<bool> _1)
	{
		if (_1 == null || _1.State == Task.TaskState.Stopped || _1 == null)
		{
			return false;
		}
		_1.AppendPipeLineEndCallback(_1);
		return true;
	}

	protected void CompleteProcess(bool _1)
	{
		if (!m_isProcessEnded && m_state == UIProcessState.Started)
		{
			m_isProcessEnded = true;
			OnStop((!_1) ? StopOption.Cancel : StopOption.Complete);
		}
	}
}
