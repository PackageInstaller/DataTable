using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruTower
{
	int _0024QXd();

	void _0024rXd(JiuruTowerType _1, int _1, int _1);

	void _0024RXd(JiuruTowerType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out JiuruTowerBattleFinishInterfaceInfo _1);

	void _0024sXd(int _1);

	void _0024SXd(JiuruTowerType _1, int _1, List<BagItem> _1, out JiuruTowerSweepInterfaceInfo _1);
}
