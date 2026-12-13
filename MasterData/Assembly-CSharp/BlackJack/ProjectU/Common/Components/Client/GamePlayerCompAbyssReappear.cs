using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAbyssReappear : GamePlayerCompAbyssReappearBase, IGamePlayerCompAbyssReappear, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, IGamePlayerAbyssReappear
{
	private IAbyssReappearDataContainer _0024wab;

	private IGamePlayerCompBag _0024Wab;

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
		_0024wab = _0024kPB()._0024Jmd() as IAbyssReappearDataContainer;
		_0024Wab = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024fod(int _1, int _1, List<BagItem> _1)
	{
		_0024Wab._0024LOd(_1);
		_0024GJB(_1, _1);
	}

	public void _0024Fod(int _1, int _1)
	{
		m_compBattleBase._0024Ifd(_1);
		_0024FJB(_1);
	}

	public void _0024god(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_0024gJB(_1, _1, _1, out _1);
	}

	public AbyssReappearLevelInfo _0024God(int _1)
	{
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024IJB(_1);
		if (configDataAbyssReappearContent == null)
		{
			return null;
		}
		foreach (int levelId in configDataAbyssReappearContent.LevelIdList)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(levelId);
			if (_0024hJB(configDataAbyssReappearLevelInfo.Conditions))
			{
				int num = _0024wab._0024sle(levelId);
				if (configDataAbyssReappearLevelInfo.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower || num < configDataAbyssReappearLevelInfo.DamageRewards.Count - 1)
				{
					return _0024wab._0024ple(levelId) ?? new AbyssReappearLevelInfo(levelId);
				}
			}
		}
		return null;
	}
}
