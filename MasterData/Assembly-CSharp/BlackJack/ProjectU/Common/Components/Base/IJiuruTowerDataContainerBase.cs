using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IJiuruTowerDataContainerBase
{
	int _0024fve(JiuruTowerType _1);

	void _0024Fve(JiuruTowerType _1, int _1);

	int _0024gve(JiuruTowerType _1);

	void _0024Gve(JiuruTowerType _1, int _1);

	void _0024hve();

	int _0024Hve(JiuruTowerType _1);

	int _0024ive();

	void _0024Ive(JiuruTowerType _1);

	void _0024jve(int _1, List<int> _1);

	void _0024Jve(int _1);

	bool _0024kve(int _1 = 0);

	IEnumerable<int> _0024Kve(int _1);

	Dictionary<int, JiuruTowerFormationInfo> _0024lve();

	int _0024Lve();
}
