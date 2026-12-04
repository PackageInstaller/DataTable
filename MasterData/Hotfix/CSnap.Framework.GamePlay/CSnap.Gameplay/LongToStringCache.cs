using System.Collections.Generic;

namespace CSnap.Gameplay;

public class LongToStringCache
{
	private static readonly Dictionary<long, string> _cache = new Dictionary<long, string>(256);

	public static string ToStringCached(long value)
	{
		if (!_cache.TryGetValue(value, out var value2))
		{
			value2 = value.ToString();
			_cache.set_Item(value, value2);
		}
		return value2;
	}
}
