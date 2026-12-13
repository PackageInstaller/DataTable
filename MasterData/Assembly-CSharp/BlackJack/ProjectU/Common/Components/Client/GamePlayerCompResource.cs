using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompResource : GamePlayerCompResourceBase, IGamePlayerCompResource, IGamePlayerResource, IGamePlayerResourceBase, IGamePlayerCompResourceBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024ECb;

	private IResourceDataContainer _0024fCb;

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
		_0024ECb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024fCb = _0024kPB()._0024KLd() as IResourceDataContainer;
		return true;
	}

	public void _0024dvd(int _1, DateTime _1)
	{
		DateTime dateTime = _0024ECb._0024Jpd();
		if (_1 <= dateTime)
		{
			_0024aEe(_1);
		}
		else
		{
			_0024Zee(_1, _1);
		}
	}

	public int _0024Dvd()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RegretTimesPreFight) + _0024JuD(MonthCardEffectType.MonthCardEffectType_RegretTimes) + _0024kPB()._0024HkD(RectificationFunctionType.AddRegretChess);
	}
}
