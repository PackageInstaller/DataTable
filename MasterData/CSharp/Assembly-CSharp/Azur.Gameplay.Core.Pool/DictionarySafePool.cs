using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class DictionarySafePool<TKey, TValue> : AzurSafeCollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>
{
	protected DictionarySafePool(PoolSetting setting)
		: base(setting)
	{
	}
}
