using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class ListSafePool<T> : AzurSafeCollectionPool<List<T>, T>
{
	protected ListSafePool(PoolSetting setting)
		: base(setting)
	{
	}
}
