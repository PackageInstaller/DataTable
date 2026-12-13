using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruTower
{
	int _0024mtd();

	void _0024Mtd(JiuruTowerType _1, int _1, int _1);

	void _0024ntd(JiuruTowerType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out JiuruTowerBattleFinishInterfaceInfo _1);

	void _0024Ntd(int _1);

	void _0024otd(JiuruTowerType _1, int _1, List<BagItem> _1, out JiuruTowerSweepInterfaceInfo _1);
}
