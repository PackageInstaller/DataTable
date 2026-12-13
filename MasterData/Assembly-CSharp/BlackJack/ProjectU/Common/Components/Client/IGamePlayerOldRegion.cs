using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOldRegion : IGamePlayerOldRegionBase
{
	IEnumerable<int> _0024eTd();

	int? _0024ETd();

	void _0024fTd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024gTd(int _1);

	bool _0024GTd(int _1, out int _1, out string _1);
}
