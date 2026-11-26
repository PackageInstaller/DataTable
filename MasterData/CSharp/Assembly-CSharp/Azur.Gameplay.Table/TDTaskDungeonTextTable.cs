using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskDungeonTextTable : TDBaseTable<TDTaskDungeonTextTable, TDTaskDungeonText, int>
{
	protected override string tableName => "task_dungeon_text";

	protected override string fingerprint => "e8588ef985cdf91562fed7b5f7e166cd";

	protected override TDTaskDungeonText OnGenData(TDTaskDungeonText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "dungeonId", 0 },
			{ "uiText", 1 }
		};
	}
}
