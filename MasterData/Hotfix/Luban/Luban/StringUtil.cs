using System.Collections.Generic;

namespace Luban;

public static class StringUtil
{
	public static string CollectionToString<T>(IEnumerable<T> collection)
	{
		return string.Join(",", collection);
	}
}
