using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class AdsFilterManager
{
	private static AdsKeyWordsInfo _0024eX = new AdsKeyWordsInfo();

	public static bool _0024uCb(string p1)
	{
		return false;
	}

	public static string _0024UCb(string p1)
	{
		return _0024VCb(_0024WCb(_0024wCb(_0024xCb(_0024XCb(p1)))));
	}

	public static void _0024vCb(List<string> p1)
	{
	}

	private static string _0024VCb(string p1)
	{
		string replacement = "";
		return new Regex("[^\\u4e00-\\u9fa5^a-z^0-9]").Replace(p1, replacement);
	}

	private static string _0024wCb(string p1)
	{
		string replacement = "";
		return new Regex("^\\d+_").Replace(p1, replacement);
	}

	private static string _0024WCb(string p1)
	{
		foreach (KeyValuePair<int, ConfigDataAdsReplaceNumberInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceNumberInfo())
		{
			p1.Replace(item.Value.Src, item.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceWordInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceWordInfo())
		{
			p1.Replace(item2.Value.Src, item2.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceSignInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceSignInfo())
		{
			p1.Replace(item3.Value.Src, item3.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplaceEmocticonInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplaceEmocticonInfo())
		{
			p1.Replace(item4.Value.Src, item4.Value.Dest);
		}
		foreach (KeyValuePair<int, ConfigDataAdsReplacePunctuationInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataAdsReplacePunctuationInfo())
		{
			p1.Replace(item5.Value.Src, item5.Value.Dest);
		}
		return p1.ToLower();
	}

	private static string _0024xCb(string p1)
	{
		char[] array = p1.ToCharArray();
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

	private static string _0024XCb(string p1)
	{
		return "";
	}
}
