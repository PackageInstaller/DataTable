using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDWordsTable : TDBaseTable<TDWordsTable, TDWords, VString>
{
	protected override string tableName => "words";

	protected override string fingerprint => "a0e0364c4b746bc7c094a91265761278";

	private static TDWords GetWordsData(string key)
	{
		return GetData(key);
	}

	protected override void ClearExtend()
	{
	}

	public static string GetValue(string key)
	{
		TDWords data = GetData(key);
		string.IsNullOrEmpty(data.title);
		return data.words.value;
	}

	public static string Get(string key)
	{
		TDWords wordsData = GetWordsData(key);
		string.IsNullOrEmpty(wordsData.title);
		return wordsData.words.value;
	}

	public static string Get<T1>(string key, T1 arg)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg);
		}
		return string.Empty;
	}

	public static string Get<T1, T2>(string key, T1 arg1, T2 arg2)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2);
		}
		return string.Empty;
	}

	public static string Get<T1, T2, T3>(string key, T1 arg1, T2 arg2, T3 arg3)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2, arg3);
		}
		return string.Empty;
	}

	public static string Get<T1, T2, T3, T4>(string key, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2, arg3, arg4);
		}
		return string.Empty;
	}

	public static string Get<T1, T2, T3, T4, T5>(string key, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2, arg3, arg4, arg5);
		}
		return string.Empty;
	}

	public static string Get<T1, T2, T3, T4, T5, T6>(string key, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2, arg3, arg4, arg5, arg6);
		}
		return string.Empty;
	}

	public static string Get<T1, T2, T3, T4, T5, T6, T7>(string key, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
	{
		TDWords wordsData = GetWordsData(key);
		if (!string.IsNullOrEmpty(wordsData.title))
		{
			return StringTool.Format(wordsData.words.value, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
		}
		return string.Empty;
	}

	public static TDWords GetData(string key)
	{
		return TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().BaseGetData(key.ToVString(), TableConfig.showErrorTips);
	}

	protected override TDWords OnGenData(TDWords data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "title", 0 },
			{ "type", 1 },
			{ "words", 2 }
		};
	}
}
