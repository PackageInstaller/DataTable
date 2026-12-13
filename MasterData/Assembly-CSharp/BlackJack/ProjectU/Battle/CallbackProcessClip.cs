using System;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class CallbackProcessClip : ProcessClip
{
	public Action action;

	public static CallbackProcessClip Create(Action _1)
	{
		CallbackProcessClip callbackProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CallbackProcessClip>();
		callbackProcessClip.action = _1;
		return callbackProcessClip;
	}

	protected override void OnStartClip()
	{
		if (action != null)
		{
			action();
			End();
		}
		else
		{
			End();
		}
	}

	public override void OnRelease()
	{
		action = null;
		base.OnRelease();
	}
}
