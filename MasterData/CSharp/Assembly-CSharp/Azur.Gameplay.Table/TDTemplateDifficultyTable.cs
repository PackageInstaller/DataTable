using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplateDifficultyTable : TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>
{
	protected override string tableName => "template_difficulty";

	protected override string fingerprint => "d86a37cb82bcc0105fa1a922075c78ef";

	protected override void ClearExtend()
	{
	}

	protected override TDTemplateDifficulty OnGenData(TDTemplateDifficulty data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "difficulty", 1 },
			{ "type", 2 },
			{ "level", 3 },
			{ "baseAttribute", 4 }
		};
	}
}
