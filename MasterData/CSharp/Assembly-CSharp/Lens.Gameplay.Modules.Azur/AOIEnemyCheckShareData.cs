using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class AOIEnemyCheckShareData
{
	public ConcurrentDictionary<ulong, List<int>> enemyGroupDict;

	public ConcurrentDictionary<int, int> specialKiboTypeDict;
}
