using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerJiuruTowerBase
{
	bool _0024LvD();

	bool _0024mvD(JiuruTowerType _1);

	bool _0024MvD(JiuruTowerType _1, int _1, int _1, out int _1);

	bool _0024nvD(int _1, out int _1);

	bool _0024NvD(JiuruTowerType _1, int _1, out int _1);

	bool _0024ovD(int _1);

	int _0024OvD(JiuruTowerType _1);

	int _0024pvD(JiuruTowerType _1);

	Dictionary<int, JiuruTowerFormationInfo> _0024PvD();

	int _0024qvD(JiuruTowerType _1);

	int _0024QvD();
}
