using System;

namespace Azur.Gameplay.Struct;

public class HashList<TKey, TValue> : HashListBase<TKey, TValue>
{
	public Func<TValue, TKey> keyMapping;

	public HashList(Func<TValue, TKey> keyMapping)
	{
		this.keyMapping = keyMapping;
	}

	public void SetKeyMapping(Func<TValue, TKey> keyMapping)
	{
		this.keyMapping = keyMapping;
		RebuildDictionary();
	}

	public override TKey ToKey(TValue value)
	{
		if (keyMapping != null)
		{
			return keyMapping(value);
		}
		return default;
	}
}
