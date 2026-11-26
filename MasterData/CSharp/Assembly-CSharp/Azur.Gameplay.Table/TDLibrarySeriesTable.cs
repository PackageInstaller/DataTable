using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDLibrarySeriesTable : TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>
{
	protected override string tableName => "library_series";

	protected override string fingerprint => "a9590090a4f4089e954f80a6e4870dd1";

	public static int GetIdBySubId(int subId)
	{
		foreach (KeyValuePair<int, TDLibrarySeries> item in TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance())
		{
			TDLibrarySeries value = item.Value;
			if (value.subId != null && value.subId.Contains(subId))
			{
				return value.id;
			}
		}
		return 0;
	}

	public static TDLibrarySeries? GetTplBySubId(int subId)
	{
		foreach (KeyValuePair<int, TDLibrarySeries> item in TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetInstance())
		{
			TDLibrarySeries value = item.Value;
			if (value.subId != null && value.subId.Contains(subId))
			{
				return value;
			}
		}
		return null;
	}

	protected override TDLibrarySeries OnGenData(TDLibrarySeries data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "category", 3 },
			{ "bg", 4 },
			{ "intro", 5 },
			{ "subId", 6 }
		};
	}
}
