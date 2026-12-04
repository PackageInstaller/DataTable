using System;

namespace CSnap.Client;

public struct delaySkillDescRefreshSignal(Action<SkillItemInfo> _action, SkillItemInfo _data)
{
	public Action<SkillItemInfo> action = _action;

	public SkillItemInfo data = _data;

	public void GetNotify()
	{
		action(data);
	}

	public void Reset()
	{
		action = null;
		data = null;
	}
}
