using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharDataTable : TDBaseTable<TDCharDataTable, TDCharData, int>
{
	protected override string tableName => "char_data";

	protected override string fingerprint => "7b68a51067618e49827131283a663425";

	protected override TDCharData OnGenData(TDCharData data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "characterName", 1 },
			{ "characterBirthday", 2 },
			{ "characterGroup", 3 },
			{ "characterRace", 4 },
			{ "cvName", 5 },
			{ "cv_chs", 6 },
			{ "cv_jp", 7 },
			{ "cv_en", 8 },
			{ "cv_kr", 9 },
			{ "cv_cht", 10 },
			{ "introduction", 11 },
			{ "characterStory", 12 },
			{ "characterVoice", 13 },
			{ "characterPlot", 14 }
		};
	}
}
