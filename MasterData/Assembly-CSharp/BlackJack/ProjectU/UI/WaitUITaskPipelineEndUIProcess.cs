using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WaitUITaskPipelineEndUIProcess : UITaskOpenUIProcessBase
{
	private bool m_isPipelineEnded;

	public WaitUITaskPipelineEndUIProcess(Type _1, Action _1, ProcessExecMode _1)
		: base(_1, _1, _1)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!IsValid())
		{
			CompletePipeline(_1: false);
			return;
		}
		UITask  = FindTargetTask();
		if (TryListenRunningPipeLine())
		{
			return;
		}
		if (UITaskOpenUIProcessBase.IsTargetRunning())
		{
			CompletePipeline(_1: true);
		}
		else if (!TryStartTargetTask(out ) && !m_isPipelineEnded)
		{
			CompletePipeline(_1: false);
		}
		else if (!m_isPipelineEnded)
		{
			if ( == null)
			{
				CompletePipeline(_1: false);
			}
			else if (!TryListenRunningPipeLine())
			{
				CompletePipeline(_1: true);
			}
		}
	}

	private bool TryListenRunningPipeLine(UITask _1)
	{
		if (_1 == null || !_1.IsCurrentPipeLineRunning())
		{
			return false;
		}
		UITaskOpenUIProcessBase.TryAppendPipeLineEndCallback(_1, OnPipelineEnd);
		return true;
	}

	private void OnPipelineEnd(bool _1)
	{
		CompletePipeline(_1);
	}

	private void CompletePipeline(bool _1)
	{
		if (!m_isPipelineEnded)
		{
			m_isPipelineEnded = true;
			CompleteProcess(_1);
		}
	}
}
