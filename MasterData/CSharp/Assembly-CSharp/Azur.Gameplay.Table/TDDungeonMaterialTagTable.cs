using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonMaterialTagTable : TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>
{
	protected override string tableName => "dungeon_material_tag";

	protected override string fingerprint => "bf913adf7e7aa87f13e63b4cc6d9ef9d";

	protected override TDDungeonMaterialTag OnGenData(TDDungeonMaterialTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "unlock", 2 },
			{ "showCondition", 3 },
			{ "sort", 4 },
			{ "bg", 5 }
		};
	}
}
