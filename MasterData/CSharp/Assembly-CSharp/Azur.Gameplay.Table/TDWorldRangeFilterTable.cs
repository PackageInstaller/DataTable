using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldRangeFilterTable : TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>
{
	private Dictionary<int, string> m_IDAndDesc = new Dictionary<int, string>();

	protected override string tableName => "world_range_filter";

	protected override string fingerprint => "ba5ec4a709b458db5fe5b0a3b08c611a";

	protected override void ClearExtend()
	{
		m_IDAndDesc.Clear();
	}

	protected override void CompleteRowAdd(TDWorldRangeFilter tdData)
	{
		int id = tdData.id;
		if (!m_IDAndDesc.ContainsKey(id))
		{
			m_IDAndDesc.Add(id, tdData.note.value);
		}
	}

	public Dictionary<int, string> GetIDAndDesc()
	{
		EnsureDataParsed();
		return m_IDAndDesc;
	}

	protected override TDWorldRangeFilter OnGenData(TDWorldRangeFilter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "note", 2 },
			{ "centerPoints", 3 },
			{ "ranges", 4 },
			{ "filters", 5 },
			{ "filterData", 6 },
			{ "pos", 7 },
			{ "templateName", 8 },
			{ "filterDesc", 9 },
			{ "posDesc", 10 }
		};
	}
}
