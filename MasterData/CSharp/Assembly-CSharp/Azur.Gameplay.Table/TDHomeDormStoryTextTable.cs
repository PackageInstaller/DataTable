using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormStoryTextTable : TDBaseTable<TDHomeDormStoryTextTable, TDHomeDormStoryText, int>
{
	protected override string tableName => "home_dorm_story_text";

	protected override string fingerprint => "900c9e655cf2384e7b61280b630f2fdd";

	protected override TDHomeDormStoryText OnGenData(TDHomeDormStoryText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "Speaker_Name", 1 },
			{ "Dialog_Detail", 2 }
		};
	}
}
