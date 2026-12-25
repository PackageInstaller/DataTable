using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class CustomUIProcess : UIProcess
{
	public delegate void UIProcessExecutor(Action<bool> p1);

	private readonly UIProcessExecutor m_processExecutor;

	public CustomUIProcess(UIProcessExecutor p1, ProcessExecMode p2)
		: base(p2)
	{
		m_processExecutor = p1;
	}

	protected override void OnStart()
	{
		if (m_processExecutor != null)
		{
			m_processExecutor(OnUIProcessExecutorFinished);
		}
		else
		{
			OnUIProcessExecutorFinished(p1: true);
		}
		base.OnStart();
	}

	protected override void OnCancel()
	{
		if (m_state == UIProcessState.Canceled)
		{
			return;
		}
		m_state = UIProcessState.Canceled;
		if (m_childList != null)
		{
			m_childList.ForEach((UIProcess p1) =>
			{
				p1.Stop(StopOption.Cancel);
			});
		}
		OnProcessEnd(p1: false);
	}

	protected override void OnChildCancel(UIProcess p1)
	{
		OnCancel();
	}

	private void OnUIProcessExecutorFinished(bool p1)
	{
		OnStop((!p1) ? StopOption.Cancel : StopOption.Complete);
	}
}
