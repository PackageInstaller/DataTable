using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDCommonConditionOpenpageTable : TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>
{
	private Dictionary<VString, int> m_DataDic = new Dictionary<VString, int>();

	protected override string tableName => "common_condition_openpage";

	protected override string fingerprint => "db9cc6dc18b8ded4ffb7c9e37c48943a";

	protected override void ClearExtend()
	{
		m_DataDic.Clear();
	}

	protected override void CompleteRowAdd(TDCommonConditionOpenpage tdData)
	{
		m_DataDic.set_Item(tdData.prefebVStr, tdData.id);
	}

	public static uint GetPageIDByName(string pageName)
	{
		TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().EnsureDataParsed();
		Dictionary<VString, int> dataDic = TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().m_DataDic;
		if (dataDic != null && dataDic.Count > 0 && dataDic.TryGetValue(pageName.ToVString(), out var value))
		{
			return (uint)value;
		}
		return 0u;
	}

	protected override TDCommonConditionOpenpage OnGenData(TDCommonConditionOpenpage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "prefeb", 1 },
			{ "condition", 2 }
		};
	}
}
