using System.Collections.Generic;
using System.Text;

namespace CSnap.Gameplay;

public class IntToStringCache
{
	private static readonly Dictionary<int, string> _cache = new Dictionary<int, string>(512);

	private static readonly Dictionary<int, string> _cacheMS = new Dictionary<int, string>(512);

	private static readonly string[] _paddingCache = new string[10];

	private static StringBuilder sbPing = new StringBuilder(32);

	private const string msStr = "ms";

	public static string ToStringCachedMS(int value)
	{
		if (!_cacheMS.TryGetValue(value, out var value2))
		{
			sbPing.Clear();
			sbPing.Append(value.ToString());
			sbPing.Append("ms");
			value2 = sbPing.ToString();
			_cacheMS.set_Item(value, value2);
		}
		return value2;
	}

	public static string ToStringCached(int value)
	{
		if (!_cache.TryGetValue(value, out var value2))
		{
			value2 = value.ToString();
			_cache.set_Item(value, value2);
		}
		return value2;
	}

	public static string ToD2StringCached(int value)
	{
		string text;
		if (value >= 0 && value < 10)
		{
			text = _paddingCache[value];
			if (string.IsNullOrEmpty(text))
			{
				text = value.ToString("D2");
				_paddingCache[value] = text;
			}
		}
		else
		{
			text = ToStringCached(value);
		}
		return text;
	}
}
