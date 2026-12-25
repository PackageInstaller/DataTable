using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class CommonReportLog
{
	public static string CollectionReportLog<T>(IEnumerable<T> p1, string p2, string p3 = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(p3))
		{
			p3 = " ";
		}
		stringBuilder.AppendFormat("{0} : ", p2);
		foreach (T item in p1)
		{
			stringBuilder.AppendFormat("{0}{1}", item, p3);
		}
		return stringBuilder.ToString();
	}

	public static string InitDictionary(Dictionary<int, int> p1, string p2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} : ", p2);
		foreach (KeyValuePair<int, int> item in p1)
		{
			stringBuilder.AppendFormat("[{0} = {1}] ", item.Key, item.Value);
		}
		return stringBuilder.ToString();
	}
}
