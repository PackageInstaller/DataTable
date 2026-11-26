using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonMaterialDiffTable : TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>
{
	protected override string tableName => "dungeon_material_diff";

	protected override string fingerprint => "f879dafcaf8e116307f28d1a8255d450";

	protected override TDDungeonMaterialDiff OnGenData(TDDungeonMaterialDiff data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "diff", 1 },
			{ "name", 2 },
			{ "pic", 3 }
		};
	}
}
