using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class CommonReportLog
{
	public static string CollectionReportLog<T>(IEnumerable<T> _1, string _1, string _1 = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(_1))
		{
			_1 = " ";
		}
		stringBuilder.AppendFormat("{0} : ", _1);
		foreach (T item in _1)
		{
			stringBuilder.AppendFormat("{0}{1}", item, _1);
		}
		return stringBuilder.ToString();
	}

	public static string InitDictionary(Dictionary<int, int> _1, string _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} : ", _1);
		foreach (KeyValuePair<int, int> item in _1)
		{
			stringBuilder.AppendFormat("[{0} = {1}] ", item.Key, item.Value);
		}
		return stringBuilder.ToString();
	}
}
