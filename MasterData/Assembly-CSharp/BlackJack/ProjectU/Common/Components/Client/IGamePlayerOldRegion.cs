using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerOldRegion : IGamePlayerOldRegionBase
{
	IEnumerable<int> _0024oyd();

	int? _0024Oyd();

	void _0024pyd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024qyd(int _1);

	bool _0024Qyd(int _1, out int _1, out string _1);
}
