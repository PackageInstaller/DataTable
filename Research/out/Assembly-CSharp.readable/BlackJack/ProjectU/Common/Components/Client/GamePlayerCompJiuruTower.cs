using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompJiuruTower : GamePlayerCompJiuruTowerBase, IGamePlayerCompJiuruTower, IGamePlayerCompJiuruTowerBase, IGamePlayerComp, IGamePlayerJiuruTowerBase, IGamePlayerJiuruTower
{
	public GamePlayerCompJiuruTower(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public int _0024SYd()
	{
		return 0;
	}

	public void _0024tYd(JiuruTowerType p1, int p2, int p3)
	{
		_0024hZB(p1, p2, p3);
	}

	public void _0024TYd(JiuruTowerType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<BagItem> p7, out JiuruTowerBattleFinishInterfaceInfo p8)
	{
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024QUd();
		BattleType p9 = m_compBattleBase._0024kKd();
		p8 = new JiuruTowerBattleFinishInterfaceInfo();
		p8.TowerType = p1;
		p8.LevelId = p2;
		p8.SubLevelId = p3;
		p8.IsWin = p5;
		p8.GainAchievements.AddRange(p6);
		if (p7 != null)
		{
			p8.CompletedRewards.AddRange(p7);
		}
		if (p4 != null && p4.m_battleState > 4)
		{
			string key = m_compBasicCtxBase._0024qkD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & p5)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			}
			_0024HZB(p1, p2, p3, p5, value, p6);
			IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
			if (p7 != null && p7.Count > 0)
			{
				gamePlayerCompBag._0024Rud(p7);
			}
			if (p5 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Eld(p9, p4, battleResultStatInfo._0024Sfb());
			}
		}
	}

	public void _0024uYd(int p1)
	{
		_0024iZB(p1);
	}

	public void _0024UYd(JiuruTowerType p1, int p2, List<BagItem> p3, out JiuruTowerSweepInterfaceInfo p4)
	{
		p4 = new JiuruTowerSweepInterfaceInfo();
		p4.TowerType = p1;
		p4.MaterialIdx = p2;
		if (p3 != null)
		{
			p4.CompletedRewards.AddRange(p3);
		}
		_0024IZB(p1, p2);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (p3 != null && p3.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p3);
		}
	}
}
