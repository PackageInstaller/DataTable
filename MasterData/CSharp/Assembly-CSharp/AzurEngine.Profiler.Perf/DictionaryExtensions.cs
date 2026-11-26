using System.Collections.Generic;

namespace AzurEngine.Profiler.Perf;

public static class DictionaryExtensions
{
	public static Dictionary<string, object> MergeWith(this Dictionary<string, object> first, Dictionary<string, object> second)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(first);
		foreach (KeyValuePair<string, object> item in second)
		{
			dictionary.set_Item(item.Key, item.Value);
		}
		return dictionary;
	}
}
