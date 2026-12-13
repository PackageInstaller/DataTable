using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WaitUITaskLoadAllResCompletedUIProcess : UITaskOpenUIProcessBase
{
	private bool m_isWaitEnded;

	public WaitUITaskLoadAllResCompletedUIProcess(Type _1, Action _1, ProcessExecMode _1)
		: base(_1, _1, _1)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		UITask ;
		if (!IsValid())
		{
			CompleteWait(_1: false);
		}
		else if (TryFindOrStartTargetTask(out ))
		{
			CompleteIfTargetReadyOrListen();
		}
	}

	private bool TryFindOrStartTargetTask(out UITask _1)
	{
		_1 = FindTargetTask();
		if (_1 == null)
		{
			return TryStartTargetTaskForWait(out _1);
		}
		if (_1.State == Task.TaskState.Stopped)
		{
			CompleteWait(_1: false);
			return false;
		}
		if (_1.State != Task.TaskState.Init)
		{
			return true;
		}
		return TryStartTargetTaskForWait(out _1);
	}

	private bool TryStartTargetTaskForWait(out UITask _1)
	{
		if (TryStartTargetTask(out _1))
		{
			return true;
		}
		CompleteWait(_1: false);
		return false;
	}

	private void CompleteIfTargetReadyOrListen(UITask _1)
	{
		if (_1 == null)
		{
			CompleteWait(_1: false);
		}
		else if (_1.IsPipeLineBlockedOnAllResReady() || !_1.IsCurrentPipeLineRunning())
		{
			CompleteWait(_1: true);
		}
		else
		{
			ListenTargetLoadAllResCompleted(_1);
		}
	}

	private void ListenTargetLoadAllResCompleted(UITask _1)
	{
		if (!UITaskOpenUIProcessBase.TryAppendAllResReadyCallback(_1, OnLoadAllResCompleted))
		{
			CompleteWait(_1: false);
		}
		else
		{
			UITaskOpenUIProcessBase.TryAppendPipeLineEndCallback(_1, OnPipelineEndBeforeAllResReady);
		}
	}

	private void OnLoadAllResCompleted()
	{
		CompleteWait(_1: true);
	}

	private void OnPipelineEndBeforeAllResReady(bool _1)
	{
		CompleteWait(_1);
	}

	private void CompleteWait(bool _1)
	{
		if (!m_isWaitEnded)
		{
			m_isWaitEnded = true;
			CompleteProcess(_1);
		}
	}
}
