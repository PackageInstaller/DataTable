using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class ListPool<T> : AzurCollectionPool<List<T>, T>
{
	protected ListPool(PoolSetting setting)
		: base(setting)
	{
	}
}
