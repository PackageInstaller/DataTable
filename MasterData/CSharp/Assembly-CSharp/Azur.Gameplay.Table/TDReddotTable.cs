using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDReddotTable : TDBaseTable<TDReddotTable, TDReddot, int>
{
	private Dictionary<VString, List<string>> m_queryTree = new Dictionary<VString, List<string>>();

	private Dictionary<VString, TDReddot> strDict = new Dictionary<VString, TDReddot>();

	protected override string tableName => "reddot";

	protected override string fingerprint => "e33197efec6f1d6caaa578f5da712b83";

	protected override void ClearExtend()
	{
		strDict.Clear();
	}

	protected override void CompleteRowAdd(TDReddot tdData)
	{
		if (tdData.parentId != 0)
		{
			VString nameVStr = TDBaseTable<TDReddotTable, TDReddot, int>.GetData(tdData.parentId).nameVStr;
			if (!m_queryTree.TryGetValue(nameVStr, out var value))
			{
				value = new List<string>();
				m_queryTree.Add(nameVStr, value);
			}
			value.Add(tdData.name);
		}
		strDict.TryAdd(tdData.nameVStr, tdData);
	}

	public static List<string> GetChildren(string id)
	{
		TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().EnsureDataParsed();
		TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().m_queryTree.TryGetValue(id.ToVString(), out var value);
		return value;
	}

	public static TDReddot GetDataByName(string name)
	{
		TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDReddotTable, TDReddot, int>.GetInstance().strDict.TryGetValue(name.ToVString(), out var value))
		{
			return value;
		}
		return default;
	}

	protected override TDReddot OnGenData(TDReddot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "parentId", 2 },
			{ "path", 3 },
			{ "type", 4 },
			{ "position", 5 }
		};
	}
}
