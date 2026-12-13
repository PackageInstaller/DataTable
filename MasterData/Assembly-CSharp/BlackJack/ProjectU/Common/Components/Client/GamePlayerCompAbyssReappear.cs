using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAbyssReappear : GamePlayerCompAbyssReappearBase, IGamePlayerCompAbyssReappear, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, IGamePlayerAbyssReappear
{
	private IAbyssReappearDataContainer _0024Rcb;

	private IGamePlayerCompBag _0024scb;

	public GamePlayerCompAbyssReappear(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Rcb = _0024fQB()._0024MQd() as IAbyssReappearDataContainer;
		_0024scb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024jSd(int _1, int _1, List<BagItem> _1)
	{
		_0024scb._0024Ptd(_1);
		_0024FKB(_1, _1);
	}

	public void _0024JSd(int _1, int _1)
	{
		m_compBattleBase._0024KJd(_1);
		_0024EKB(_1);
	}

	public void _0024kSd(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_0024fKB(_1, _1, _1, out _1);
	}

	public AbyssReappearLevelInfo _0024KSd(int _1)
	{
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024HKB(_1);
		if (configDataAbyssReappearContent == null)
		{
			return null;
		}
		foreach (int levelId in configDataAbyssReappearContent.LevelIdList)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(levelId);
			if (_0024gKB(configDataAbyssReappearLevelInfo.Conditions))
			{
				int num = _0024Rcb._0024mRe(levelId);
				if (configDataAbyssReappearLevelInfo.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower || num < configDataAbyssReappearLevelInfo.DamageRewards.Count - 1)
				{
					return _0024Rcb._0024jRe(levelId) ?? new AbyssReappearLevelInfo(levelId);
				}
			}
		}
		return null;
	}
}
