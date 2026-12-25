using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAbyssReappear : GamePlayerCompAbyssReappearBase, IGamePlayerCompAbyssReappear, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, IGamePlayerAbyssReappear
{
	private IAbyssReappearDataContainer _0024pCb;

	private IGamePlayerCompBag _0024PCb;

	public GamePlayerCompAbyssReappear(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pCb = _0024NrB()._0024ORd() as IAbyssReappearDataContainer;
		_0024PCb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024lTd(int p1, int p2, List<BagItem> p3)
	{
		_0024PCb._0024Rud(p3);
		_0024olB(p1, p2);
	}

	public void _0024LTd(int p1, int p2)
	{
		m_compBattleBase._0024MKd(p2);
		_0024nlB(p1);
	}

	public void _0024mTd(int p1, BattleRecord p2, BattleResultStatInfo p3, out List<CharSimpleInfo> p4)
	{
		_0024NlB(p1, p2, p3, out p4);
	}

	public AbyssReappearLevelInfo _0024MTd(int p1)
	{
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024qlB(p1);
		if (configDataAbyssReappearContent == null)
		{
			return null;
		}
		foreach (int levelId in configDataAbyssReappearContent.LevelIdList)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(levelId);
			if (_0024OlB(configDataAbyssReappearLevelInfo.Conditions))
			{
				int num = _0024pCb._0024bte(levelId);
				if (configDataAbyssReappearLevelInfo.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower || num < configDataAbyssReappearLevelInfo.DamageRewards.Count - 1)
				{
					return _0024pCb._0024ySe(levelId) ?? new AbyssReappearLevelInfo(levelId);
				}
			}
		}
		return null;
	}
}
