using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDLibraryReadingsTable : TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>
{
	protected override string tableName => "library_readings";

	protected override string fingerprint => "49c78de286509ca3257698ca1aae86ee";

	protected override TDLibraryReadings OnGenData(TDLibraryReadings data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "subTitle", 1 },
			{ "chapter", 2 },
			{ "chapterIcon", 3 },
			{ "detail", 4 },
			{ "author", 5 }
		};
	}
}
