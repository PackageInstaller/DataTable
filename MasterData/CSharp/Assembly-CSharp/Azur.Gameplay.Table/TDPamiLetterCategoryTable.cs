using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiLetterCategoryTable : TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>
{
	private List<TDPamiLetterCategory> m_DataList = new List<TDPamiLetterCategory>();

	protected override string tableName => "pami_letter_category";

	protected override string fingerprint => "b77b4f940fcda371fc59d454127a4228";

	public static List<TDPamiLetterCategory> GetDataList()
	{
		TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().EnsureDataParsed();
		return TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().m_DataList;
	}

	protected override void ClearExtend()
	{
		m_DataList.Clear();
	}

	protected override void CompleteRowAdd(TDPamiLetterCategory tdData)
	{
		m_DataList.Add(tdData);
	}

	protected override TDPamiLetterCategory OnGenData(TDPamiLetterCategory data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "systemId", 2 },
			{ "show", 3 }
		};
	}
}
