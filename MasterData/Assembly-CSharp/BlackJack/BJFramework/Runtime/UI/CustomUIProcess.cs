using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class CustomUIProcess : UIProcess
{
	public delegate void UIProcessExecutor(Action<bool> _1);

	private readonly UIProcessExecutor m_processExecutor;

	public CustomUIProcess(UIProcessExecutor _1, ProcessExecMode _1)
		: base(_1)
	{
		m_processExecutor = _1;
	}

	protected override void OnStart()
	{
		if (m_processExecutor != null)
		{
			m_processExecutor(OnUIProcessExecutorFinished);
		}
		else
		{
			OnUIProcessExecutorFinished(_1: true);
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
			m_childList.ForEach((UIProcess uIProcess) =>
			{
				uIProcess.Stop(StopOption.Cancel);
			});
		}
		OnProcessEnd(_1: false);
	}

	protected override void OnChildCancel(UIProcess _1)
	{
		OnCancel();
	}

	private void OnUIProcessExecutorFinished(bool _1)
	{
		OnStop((!_1) ? StopOption.Cancel : StopOption.Complete);
	}
}
