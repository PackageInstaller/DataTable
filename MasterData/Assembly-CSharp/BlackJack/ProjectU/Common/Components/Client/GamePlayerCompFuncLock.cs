using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFuncLock(IGamePlayerCompOwner _1) : GamePlayerCompFuncLockBase(_1), IGamePlayerCompFuncLock, IGamePlayerCompFuncLockBase, IGamePlayerComp, IGamePlayerFuncLockBase, IGamePlayerFuncLock
{
	private readonly Dictionary<LockedGameFunction, List<LockGameFuncParam>> _0024gBb = new Dictionary<LockedGameFunction, List<LockGameFuncParam>>();

	public void _0024ksd(LockedGameFunction _1, List<LockGameFuncParam> _1)
	{
		if (!_0024gBb.TryGetValue(_1, out var value))
		{
			value = new List<LockGameFuncParam>();
			value.AddRange(_1);
			_0024gBb.Add(_1, value);
		}
		else
		{
			value.Clear();
			value.AddRange(_1);
		}
	}

	public IEnumerable<LockGameFuncParam> _0024Ksd(LockedGameFunction _1)
	{
		_0024gBb.TryGetValue(_1, out var value);
		return value;
	}

	public override bool _0024lsd(LockedGameFunction _1, int _1, string _1 = null)
	{
		if (!_0024gBb.TryGetValue(_1, out var value))
		{
			return false;
		}
		LockGameFuncParam lockGameFuncParam = value.Find((LockGameFuncParam lockGameFuncParam2) => lockGameFuncParam2.P1 == _1);
		if (lockGameFuncParam == null)
		{
			return false;
		}
		if (_1 != null)
		{
			return lockGameFuncParam.P2.Contains(_1);
		}
		return true;
	}
}
