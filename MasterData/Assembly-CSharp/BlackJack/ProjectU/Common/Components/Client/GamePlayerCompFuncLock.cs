using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFuncLock(IGamePlayerCompOwner p1) : GamePlayerCompFuncLockBase(p1), IGamePlayerCompFuncLock, IGamePlayerCompFuncLockBase, IGamePlayerComp, IGamePlayerFuncLockBase, IGamePlayerFuncLock
{
	private readonly Dictionary<LockedGameFunction, List<LockGameFuncParam>> _0024zDb = new Dictionary<LockedGameFunction, List<LockGameFuncParam>>();

	public void _0024qXd(LockedGameFunction p1, List<LockGameFuncParam> p2)
	{
		if (!_0024zDb.TryGetValue(p1, out var value))
		{
			value = new List<LockGameFuncParam>();
			value.AddRange(p2);
			_0024zDb.Add(p1, value);
		}
		else
		{
			value.Clear();
			value.AddRange(p2);
		}
	}

	public IEnumerable<LockGameFuncParam> _0024QXd(LockedGameFunction p1)
	{
		_0024zDb.TryGetValue(p1, out var value);
		return value;
	}

	public override bool _0024rXd(LockedGameFunction p1, int p2, string p3 = null)
	{
		if (!_0024zDb.TryGetValue(p1, out var value))
		{
			return false;
		}
		LockGameFuncParam lockGameFuncParam = value.Find((LockGameFuncParam lockGameFuncParam2) => lockGameFuncParam2.P1 == p2);
		if (lockGameFuncParam == null)
		{
			return false;
		}
		if (p3 != null)
		{
			return lockGameFuncParam.P2.Contains(p3);
		}
		return true;
	}
}
