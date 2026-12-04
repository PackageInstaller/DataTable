using System;

namespace CSnap.Client;

public struct delayRefreshBDShowSignal(Action<int, int> _action, int roleId, int bdId)
{
	public Action<int, int> action = _action;

	public int roleId = roleId;

	public int bdId = bdId;

	public void GetNotify()
	{
		action(roleId, bdId);
	}

	public void Reset()
	{
		action = null;
		roleId = 0;
		bdId = 0;
	}
}
