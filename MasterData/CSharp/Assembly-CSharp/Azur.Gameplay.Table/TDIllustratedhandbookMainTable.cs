using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIllustratedhandbookMainTable : TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>
{
	private List<int> m_illbookList;

	private Dictionary<int, TDIllustratedhandbookMain> m_illbookDic;

	public List<int> IllbookIDList
	{
		get
		{
			if (m_illbookList == null)
			{
				m_illbookList = new List<int>();
				using TableEnumerator tableEnumerator = GetEnumerator();
				while (tableEnumerator.MoveNext())
				{
					int sortID = tableEnumerator.Current.Value.sortID;
					m_illbookList.Add(sortID);
				}
			}
			return m_illbookList;
		}
	}

	public Dictionary<int, TDIllustratedhandbookMain> IllbookDic
	{
		get
		{
			if (m_illbookDic == null)
			{
				m_illbookDic = new Dictionary<int, TDIllustratedhandbookMain>();
				using TableEnumerator tableEnumerator = GetEnumerator();
				while (tableEnumerator.MoveNext())
				{
					TDIllustratedhandbookMain value = tableEnumerator.Current.Value;
					int sortID = value.sortID;
					m_illbookDic.set_Item(sortID, value);
				}
			}
			return m_illbookDic;
		}
	}

	protected override string tableName => "illustratedhandbook_main";

	protected override string fingerprint => "9303cc512903dd9508fdafba39578107";

	protected override void ClearExtend()
	{
	}

	protected override TDIllustratedhandbookMain OnGenData(TDIllustratedhandbookMain data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "areaId", 0 },
			{ "sortID", 1 },
			{ "areaName", 2 },
			{ "_note", 3 },
			{ "isLock", 4 },
			{ "icon", 5 },
			{ "page", 6 },
			{ "color", 7 },
			{ "words", 8 }
		};
	}
}
