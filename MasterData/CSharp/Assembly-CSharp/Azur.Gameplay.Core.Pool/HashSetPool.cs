using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class HashSetPool<T> : AzurCollectionPool<HashSet<T>, T>
{
	protected HashSetPool(PoolSetting setting)
		: base(setting)
	{
	}
}
