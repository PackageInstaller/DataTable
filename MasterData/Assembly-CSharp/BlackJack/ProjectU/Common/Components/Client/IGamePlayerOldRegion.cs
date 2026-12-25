using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOldRegion : IGamePlayerOldRegionBase
{
	IEnumerable<int> _0024qzd();

	int? _0024Qzd();

	void _0024rzd(bool p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6);

	void _0024szd(int p1);

	bool _0024Szd(int p1, out int p2, out string p3);
}
