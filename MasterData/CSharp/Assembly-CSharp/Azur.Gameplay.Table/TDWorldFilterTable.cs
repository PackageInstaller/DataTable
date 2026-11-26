using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldFilterTable : TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>
{
	private List<int> m_dynamicList = new List<int>();

	protected override string tableName => "world_filter";

	protected override string fingerprint => "7cc3801b813fb6979f87f66a255e7afd";

	public static List<int> GetDynamicList()
	{
		return TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().m_dynamicList;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDWorldFilter tdData)
	{
		if (tdData.ifDynamic == 1)
		{
			m_dynamicList.Add(tdData.id);
		}
	}

	protected override TDWorldFilter OnGenData(TDWorldFilter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "showType", 3 },
			{ "unlockShow", 4 },
			{ "resizingShow", 5 },
			{ "sort", 6 },
			{ "radarShow", 7 },
			{ "screeningShow", 8 },
			{ "screeningIcon", 9 },
			{ "ifDynamic", 10 },
			{ "radarDisplayDistance", 11 },
			{ "guideDisposeDistance", 12 }
		};
	}
}
