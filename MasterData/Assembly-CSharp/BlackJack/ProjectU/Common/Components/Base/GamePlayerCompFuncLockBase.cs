using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFuncLockBase : GamePlayerCompBase, IGamePlayerCompFuncLockBase, IGamePlayerComp, IGamePlayerFuncLockBase
{
	protected GamePlayerCompFuncLockBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "FuncLock";
	}

	public virtual bool _0024lsd(LockedGameFunction _1, int _1, string _1 = null)
	{
		throw new NotImplementedException();
	}
}
