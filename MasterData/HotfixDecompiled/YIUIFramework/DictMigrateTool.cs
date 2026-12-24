public static class DictMigrateTool
{
	public static void MigrateFromOdin<TKey, TValue>(Dictionary<TKey, TValue> source, YIUISerializedDictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void MigrateFromOdin<TKey, TValue>(YIUISerializedDictionary<TKey, TValue> source, YIUISerializedDictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (SerializedKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void RestoreToOdin<TKey, TValue>(YIUISerializedDictionary<TKey, TValue> source, Dictionary<TKey, TValue> target)
	{
		if (target == null)
		{
			target = new Dictionary<TKey, TValue>();
		}
		target.Clear();
		if (source == null)
		{
			source = new YIUISerializedDictionary<TKey, TValue>();
		}
		foreach (SerializedKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void RestoreToOdin<TKey, TValue>(YIUISerializedDictionary<TKey, TValue> source, YIUISerializedDictionary<TKey, TValue> target)
	{
		if (target == null)
		{
			target = new YIUISerializedDictionary<TKey, TValue>();
		}
		target.Clear();
		if (source == null)
		{
			source = new YIUISerializedDictionary<TKey, TValue>();
		}
		foreach (SerializedKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void MigrateFromOdin<TKey, TValue>(Dictionary<TKey, TValue> source, YIUISerializedRefDictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void MigrateFromOdin<TKey, TValue>(YIUISerializedRefDictionary<TKey, TValue> source, YIUISerializedRefDictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (SerializedRefKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void RestoreToOdin<TKey, TValue>(YIUISerializedRefDictionary<TKey, TValue> source, Dictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (SerializedRefKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void RestoreToOdin<TKey, TValue>(YIUISerializedRefDictionary<TKey, TValue> source, YIUISerializedRefDictionary<TKey, TValue> target)
	{
		target.Clear();
		if (source == null)
		{
			return;
		}
		foreach (SerializedRefKVPair<TKey, TValue> item in source)
		{
			target[item.Key] = item.Value;
		}
	}

	public static void MigrateSimple<T>(T sourceValue, ref T targetField)
	{
		targetField = sourceValue;
	}

	public static void MigrateListElement<T>(List<T> source, List<T> target)
	{
		if (source != null)
		{
			target?.Clear();
			for (int i = 0; i < source.Count; i++)
			{
				target.Add(source[i]);
			}
		}
	}
}
