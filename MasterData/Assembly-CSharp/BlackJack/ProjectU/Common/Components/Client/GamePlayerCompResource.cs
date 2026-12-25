using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompResource : GamePlayerCompResourceBase, IGamePlayerCompResource, IGamePlayerResource, IGamePlayerResourceBase, IGamePlayerCompResourceBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024YEb;

	private IResourceDataContainer _0024zEb;

	public GamePlayerCompResource(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024YEb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024zEb = _0024NrB()._0024Prd() as IResourceDataContainer;
		return true;
	}

	public void _0024pAD(int p1, DateTime p2)
	{
		DateTime dateTime = _0024YEb._0024PUd();
		if (p2 <= dateTime)
		{
			_0024bme(p1);
		}
		else
		{
			_0024Ame(p1, p2);
		}
	}

	public int _0024PAD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RegretTimesPreFight) + _0024dAe(MonthCardEffectType.MonthCardEffectType_RegretTimes) + _0024NrB()._0024ZqD(RectificationFunctionType.AddRegretChess);
	}
}
