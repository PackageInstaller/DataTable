using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharStoryTable : TDBaseTable<TDCharStoryTable, TDCharStory, int>
{
	protected override string tableName => "char_story";

	protected override string fingerprint => "7bb8cf52a4e3bbd19ba51f6fb0166757";

	protected override TDCharStory OnGenData(TDCharStory data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "title", 1 },
			{ "text", 2 },
			{ "unlockCondition", 3 },
			{ "unlockConditionText", 4 }
		};
	}
}
