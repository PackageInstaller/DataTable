using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFuncLockBase : GamePlayerCompBase, IGamePlayerCompFuncLockBase, IGamePlayerComp, IGamePlayerFuncLockBase
{
	protected GamePlayerCompFuncLockBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "FuncLock";
	}

	public virtual bool _0024rXd(LockedGameFunction p1, int p2, string p3 = null)
	{
		throw new NotImplementedException();
	}
}
