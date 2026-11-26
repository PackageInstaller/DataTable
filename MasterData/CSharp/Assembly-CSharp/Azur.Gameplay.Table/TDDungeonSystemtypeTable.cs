using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonSystemtypeTable : TDBaseTable<TDDungeonSystemtypeTable, TDDungeonSystemtype, int>
{
	protected override string tableName => "dungeon_systemtype";

	protected override string fingerprint => "6c1d390f32f4a9d0b41e388d6195ec5b";

	protected override TDDungeonSystemtype OnGenData(TDDungeonSystemtype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "feature", 1 }
		};
	}
}
