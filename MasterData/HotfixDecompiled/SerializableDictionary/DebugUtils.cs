public static class DebugUtils
{
	public static string ToString(Array array)
	{
		if (array == null)
		{
			return "null";
		}
		return "{" + string.Join(", ", (from object o in array
			select o.ToString()).ToArray()) + "}";
	}

	public static string ToString<TKey, TValue>(Dictionary<TKey, TValue> dict)
	{
		if (dict == null)
		{
			return "null";
		}
		return "{" + string.Join(", ", dict.Select((KeyValuePair<TKey, TValue> kvp) => kvp.Key.ToString() + ":" + kvp.Value.ToString()).ToArray()) + "}";
	}
}
