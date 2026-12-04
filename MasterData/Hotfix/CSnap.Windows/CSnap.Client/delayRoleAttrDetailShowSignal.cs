using System;

namespace CSnap.Client;

public struct delayRoleAttrDetailShowSignal(Action<AttrDetilData> _action, AttrDetilData _data)
{
	public Action<AttrDetilData> action = _action;

	public AttrDetilData data = _data;

	public void GetNotify()
	{
		action(data);
	}

	public void Reset()
	{
		action = null;
		data = default;
	}
}
