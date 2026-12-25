using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IJiuruTowerDataContainerBase
{
	int _0024oCE(JiuruTowerType p1);

	void _0024OCE(JiuruTowerType p1, int p2);

	int _0024pCE(JiuruTowerType p1);

	void _0024PCE(JiuruTowerType p1, int p2);

	void _0024qCE();

	int _0024QCE(JiuruTowerType p1);

	int _0024rCE();

	void _0024RCE(JiuruTowerType p1);

	void _0024sCE(int p1, List<int> p2);

	void _0024SCE(int p1);

	bool _0024tCE(int p1 = 0);

	IEnumerable<int> _0024TCE(int p1);

	Dictionary<int, JiuruTowerFormationInfo> _0024uCE();

	int _0024UCE();
}
