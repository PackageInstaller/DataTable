using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class OpenUITaskUIProcess : UITaskOpenUIProcessBase
{
	public OpenUITaskUIProcess(Type p1, Action p2, ProcessExecMode p3)
		: base(p1, p2, p3)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!IsValid())
		{
			CompleteProcess(p1: false);
			return;
		}
		UITask p = FindTargetTask();
		if (p != null && p.TryReturnFromAllResReadyRedirect())
		{
			CompleteProcess(p1: true);
		}
		else if (UITaskOpenUIProcessBase.IsTargetRunning(p))
		{
			CompleteProcess(p1: true);
		}
		else
		{
			CompleteProcess(TryStartTargetTask(out p));
		}
	}
}
