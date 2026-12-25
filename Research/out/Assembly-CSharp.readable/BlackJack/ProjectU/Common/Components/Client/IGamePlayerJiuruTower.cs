using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruTower
{
	int _0024SYd();

	void _0024tYd(JiuruTowerType p1, int p2, int p3);

	void _0024TYd(JiuruTowerType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<BagItem> p7, out JiuruTowerBattleFinishInterfaceInfo p8);

	void _0024uYd(int p1);

	void _0024UYd(JiuruTowerType p1, int p2, List<BagItem> p3, out JiuruTowerSweepInterfaceInfo p4);
}
