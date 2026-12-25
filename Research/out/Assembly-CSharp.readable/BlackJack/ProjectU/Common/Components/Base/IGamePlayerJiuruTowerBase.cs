using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerJiuruTowerBase
{
	bool _0024fBe();

	bool _0024FBe(JiuruTowerType p1);

	bool _0024gBe(JiuruTowerType p1, int p2, int p3, out int p4);

	bool _0024GBe(int p1, out int p2);

	bool _0024hBe(JiuruTowerType p1, int p2, out int p3);

	bool _0024HBe(int p1);

	int _0024iBe(JiuruTowerType p1);

	int _0024IBe(JiuruTowerType p1);

	Dictionary<int, JiuruTowerFormationInfo> _0024jBe();

	int _0024JBe(JiuruTowerType p1);

	int _0024kBe();
}
