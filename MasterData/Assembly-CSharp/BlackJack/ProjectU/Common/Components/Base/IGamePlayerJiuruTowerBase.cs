using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerJiuruTowerBase
{
	bool _0024dAe();

	bool _0024DAe(JiuruTowerType _1);

	bool _0024eAe(JiuruTowerType _1, int _1, int _1, out int _1);

	bool _0024EAe(int _1, out int _1);

	bool _0024fAe(JiuruTowerType _1, int _1, out int _1);

	bool _0024FAe(int _1);

	int _0024gAe(JiuruTowerType _1);

	int _0024GAe(JiuruTowerType _1);

	Dictionary<int, JiuruTowerFormationInfo> _0024hAe();

	int _0024HAe(JiuruTowerType _1);

	int _0024iAe();
}
