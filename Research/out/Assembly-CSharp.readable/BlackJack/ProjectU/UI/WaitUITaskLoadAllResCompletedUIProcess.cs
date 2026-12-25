using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WaitUITaskLoadAllResCompletedUIProcess : UITaskOpenUIProcessBase
{
	private bool m_isWaitEnded;

	public WaitUITaskLoadAllResCompletedUIProcess(Type p1, Action p2, ProcessExecMode p3)
		: base(p1, p2, p3)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		UITask p;
		if (!IsValid())
		{
			CompleteWait(p1: false);
		}
		else if (TryFindOrStartTargetTask(out p))
		{
			CompleteIfTargetReadyOrListen(p);
		}
	}

	private bool TryFindOrStartTargetTask(out UITask p1)
	{
		p1 = FindTargetTask();
		if (p1 == null)
		{
			return TryStartTargetTaskForWait(out p1);
		}
		if (p1.State == Task.TaskState.Stopped)
		{
			CompleteWait(p1: false);
			return false;
		}
		if (p1.State != Task.TaskState.Init)
		{
			return true;
		}
		return TryStartTargetTaskForWait(out p1);
	}

	private bool TryStartTargetTaskForWait(out UITask p1)
	{
		if (TryStartTargetTask(out p1))
		{
			return true;
		}
		CompleteWait(p1: false);
		return false;
	}

	private void CompleteIfTargetReadyOrListen(UITask p1)
	{
		if (p1 == null)
		{
			CompleteWait(p1: false);
		}
		else if (p1.IsPipeLineBlockedOnAllResReady() || !p1.IsCurrentPipeLineRunning())
		{
			CompleteWait(p1: true);
		}
		else
		{
			ListenTargetLoadAllResCompleted(p1);
		}
	}

	private void ListenTargetLoadAllResCompleted(UITask p1)
	{
		if (!UITaskOpenUIProcessBase.TryAppendAllResReadyCallback(p1, OnLoadAllResCompleted))
		{
			CompleteWait(p1: false);
		}
		else
		{
			UITaskOpenUIProcessBase.TryAppendPipeLineEndCallback(p1, OnPipelineEndBeforeAllResReady);
		}
	}

	private void OnLoadAllResCompleted()
	{
		CompleteWait(p1: true);
	}

	private void OnPipelineEndBeforeAllResReady(bool p1)
	{
		CompleteWait(p1);
	}

	private void CompleteWait(bool p1)
	{
		if (!m_isWaitEnded)
		{
			m_isWaitEnded = true;
			CompleteProcess(p1);
		}
	}
}
