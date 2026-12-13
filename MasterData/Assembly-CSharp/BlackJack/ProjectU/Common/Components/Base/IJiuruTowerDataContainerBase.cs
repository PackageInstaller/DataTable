using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IJiuruTowerDataContainerBase
{
	int _0024zbE(JiuruTowerType _1);

	void _0024ZbE(JiuruTowerType _1, int _1);

	int _0024aBE(JiuruTowerType _1);

	void _0024ABE(JiuruTowerType _1, int _1);

	void _0024bBE();

	int _0024BBE(JiuruTowerType _1);

	int _0024cBE();

	void _0024CBE(JiuruTowerType _1);

	void _0024dBE(int _1, List<int> _1);

	void _0024DBE(int _1);

	bool _0024eBE(int _1 = 0);

	IEnumerable<int> _0024EBE(int _1);

	Dictionary<int, JiuruTowerFormationInfo> _0024fBE();

	int _0024FBE();
}
