using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDUiDecorateTable : TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>
{
	private Dictionary<VString, VString> m_Dic;

	protected override string tableName => "ui_decorate";

	protected override string fingerprint => "f0f28e818dbdab064d17b23256ef9067";

	public static string GetValue(string key)
	{
		if (TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().m_Dic == null)
		{
			TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().m_Dic = new Dictionary<VString, VString>(TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().count);
			foreach (KeyValuePair<int, TDUiDecorate> item in TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance())
			{
				TDUiDecorate value = item.Value;
				VString key2 = value.chinese.value.ToVString();
				if (TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().m_Dic.ContainsKey(key2))
				{
					MJLog.LogError("TDOriginTextTable is exist repeat chinese = {0}", value.chinese);
				}
				else
				{
					TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().m_Dic.Add(key2, value.decoEnglishVStr);
				}
			}
		}
		if (TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().m_Dic.TryGetValue(key.ToVString(), out var value2))
		{
			return value2.value;
		}
		return "DEFAULT";
	}

	protected override void ClearExtend()
	{
		m_Dic?.Clear();
	}

	protected override TDUiDecorate OnGenData(TDUiDecorate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "chinese", 1 },
			{ "decoEnglish", 2 }
		};
	}
}
