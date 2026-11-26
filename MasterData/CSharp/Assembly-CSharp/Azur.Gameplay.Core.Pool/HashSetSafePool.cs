using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class HashSetSafePool<T> : AzurSafeCollectionPool<HashSet<T>, T>
{
	protected HashSetSafePool(PoolSetting setting)
		: base(setting)
	{
	}
}
