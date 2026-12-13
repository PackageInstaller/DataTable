using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompResource : GamePlayerCompResourceBase, IGamePlayerCompResource, IGamePlayerResource, IGamePlayerResourceBase, IGamePlayerCompResourceBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024bEb;

	private IResourceDataContainer _0024BEb;

	public GamePlayerCompResource(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024bEb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024BEb = _0024fQB()._0024Nqd() as IResourceDataContainer;
		return true;
	}

	public void _0024nZd(int _1, DateTime _1)
	{
		DateTime dateTime = _0024bEb._0024NTd();
		if (_1 <= dateTime)
		{
			_0024mKe(_1);
		}
		else
		{
			_0024LKe(_1, _1);
		}
	}

	public int _0024NZd()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RegretTimesPreFight) + _0024bZD(MonthCardEffectType.MonthCardEffectType_RegretTimes) + _0024fQB()._0024XpD(RectificationFunctionType.AddRegretChess);
	}
}
