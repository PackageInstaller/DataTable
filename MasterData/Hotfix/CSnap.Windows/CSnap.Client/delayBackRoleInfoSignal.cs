using System;
using cfg.GamePlay;

namespace CSnap.Client;

public struct delayBackRoleInfoSignal(Action<WeaponPersistenceConfigComponentData, ulong> _action, WeaponPersistenceConfigComponentData _param1, ulong _param2)
{
	public Action<WeaponPersistenceConfigComponentData, ulong> action = _action;

	public WeaponPersistenceConfigComponentData param1 = _param1;

	public ulong param2 = _param2;

	public void GetNotify()
	{
		action(param1, param2);
	}

	public void Reset()
	{
		action = null;
		param1 = null;
		param2 = 0uL;
	}
}
