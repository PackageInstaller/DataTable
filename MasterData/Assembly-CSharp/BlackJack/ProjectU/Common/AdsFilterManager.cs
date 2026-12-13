using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class AdsFilterManager
{
	private static AdsKeyWordsInfo _0024Nx = new AdsKeyWordsInfo();

	public static bool _0024pcb(string _1)
	{
		return false;
	}

	public static string _0024Pcb(string _1)
	{
		return _0024Qcb(_0024Rcb(_0024rcb(_0024scb(_0024Scb(_1)))));
	}

	public static void _0024qcb(List<string> _1)
	{
	}

	private static string _0024Qcb(string _1)
	{
		string replacement = "";
		return new Regex("[^\\u4e00-\\u9fa5^a-z^0-9]").Replace(_1, replacement);
	}

	private static string _0024rcb(string _1)
	{
		string replacement = "";
		return new Regex("^\\d+_").Replace(_1, replacement);
	}

	private static string _0024Rcb(string _1)
	{
		foreach (KeyValuePair<int, ConfigDataAdsReplaceNumberInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceNumberInfo())
		{
			_1.Replace(item.Value.Src, item.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceWordInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceWordInfo())
		{
			_1.Replace(item2.Value.Src, item2.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceSignInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceSignInfo())
		{
			_1.Replace(item3.Value.Src, item3.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceEmocticonInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceEmocticonInfo())
		{
			_1.Replace(item4.Value.Src, item4.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplacePunctuationInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplacePunctuationInfo())
		{
			_1.Replace(item5.Value.Src, item5.Value.Dest);
		}
		return _1.ToLower();
	}

	private static string _0024scb(string _1)
	{
		char[] array = _1.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == '\u3000')
			{
				array[i] = ' ';
			}
			else if (array[i] > '\uff00' && array[i] < '｟')
			{
				array[i] = (char)(array[i] - 65248);
			}
		}
		return new string(array);
	}

	private static string _0024Scb(string _1)
	{
		return "";
	}
}
