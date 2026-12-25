using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WaitUITaskPipelineEndUIProcess : UITaskOpenUIProcessBase
{
	private bool m_isPipelineEnded;

	public WaitUITaskPipelineEndUIProcess(Type p1, Action p2, ProcessExecMode p3)
		: base(p1, p2, p3)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!IsValid())
		{
			CompletePipeline(p1: false);
			return;
		}
		UITask p = FindTargetTask();
		if (TryListenRunningPipeLine(p))
		{
			return;
		}
		if (UITaskOpenUIProcessBase.IsTargetRunning(p))
		{
			CompletePipeline(p1: true);
		}
		else if (!TryStartTargetTask(out p) && !m_isPipelineEnded)
		{
			CompletePipeline(p1: false);
		}
		else if (!m_isPipelineEnded)
		{
			if (p == null)
			{
				CompletePipeline(p1: false);
			}
			else if (!TryListenRunningPipeLine(p))
			{
				CompletePipeline(p1: true);
			}
		}
	}

	private bool TryListenRunningPipeLine(UITask p1)
	{
		if (p1 == null || !p1.IsCurrentPipeLineRunning())
		{
			return false;
		}
		UITaskOpenUIProcessBase.TryAppendPipeLineEndCallback(p1, OnPipelineEnd);
		return true;
	}

	private void OnPipelineEnd(bool p1)
	{
		CompletePipeline(p1);
	}

	private void CompletePipeline(bool p1)
	{
		if (!m_isPipelineEnded)
		{
			m_isPipelineEnded = true;
			CompleteProcess(p1);
		}
	}
}
