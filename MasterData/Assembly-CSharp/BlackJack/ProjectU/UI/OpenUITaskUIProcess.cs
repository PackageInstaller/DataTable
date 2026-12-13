using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class OpenUITaskUIProcess : UITaskOpenUIProcessBase
{
	public OpenUITaskUIProcess(Type _1, Action _1, ProcessExecMode _1)
		: base(_1, _1, _1)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!IsValid())
		{
			CompleteProcess(_1: false);
			return;
		}
		UITask  = FindTargetTask();
		if ( != null && .TryReturnFromAllResReadyRedirect())
		{
			CompleteProcess(_1: true);
		}
		else if (UITaskOpenUIProcessBase.IsTargetRunning())
		{
			CompleteProcess(_1: true);
		}
		else
		{
			CompleteProcess(TryStartTargetTask(out ));
		}
	}
}
