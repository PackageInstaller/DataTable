using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class DictionaryPool<TKey, TValue> : AzurCollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>
{
	protected DictionaryPool(PoolSetting setting)
		: base(setting)
	{
	}
}
