using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompJiuruTower : GamePlayerCompJiuruTowerBase, IGamePlayerCompJiuruTower, IGamePlayerCompJiuruTowerBase, IGamePlayerComp, IGamePlayerJiuruTowerBase, IGamePlayerJiuruTower
{
	public GamePlayerCompJiuruTower(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public int _0024mtd()
	{
		return 0;
	}

	public void _0024Mtd(JiuruTowerType _1, int _1, int _1)
	{
		_0024VXB(_1, _1, _1);
	}

	public void _0024ntd(JiuruTowerType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out JiuruTowerBattleFinishInterfaceInfo _1)
	{
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024Kpd();
		BattleType battleType = m_compBattleBase._0024gfd();
		_1 = new JiuruTowerBattleFinishInterfaceInfo();
		_1.TowerType = _1;
		_1.LevelId = _1;
		_1.SubLevelId = _1;
		_1.IsWin = _1;
		_1.GainAchievements.AddRange(_1);
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null && _1.m_battleState > 4)
		{
			string key = m_compBasicCtxBase._0024PeD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & _1)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			}
			_0024wXB(_1, _1, _1, _1, value, _1);
			IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
			if (_1 != null && _1.Count > 0)
			{
				gamePlayerCompBag._0024LOd(_1);
			}
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024aFd(battleType, _1, battleResultStatInfo._0024lEb());
			}
		}
	}

	public void _0024Ntd(int _1)
	{
		_0024WXB(_1);
	}

	public void _0024otd(JiuruTowerType _1, int _1, List<BagItem> _1, out JiuruTowerSweepInterfaceInfo _1)
	{
		_1 = new JiuruTowerSweepInterfaceInfo();
		_1.TowerType = _1;
		_1.MaterialIdx = _1;
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		_0024xXB(_1, _1);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
	}
}
