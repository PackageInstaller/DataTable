using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRarityTable : TDBaseTable<TDRarityTable, TDRarity, int>
{
	protected override string tableName => "rarity";

	protected override string fingerprint => "14a23b4838eeaa3147948fb86667a155";

	protected override void ClearExtend()
	{
	}

	protected override TDRarity OnGenData(TDRarity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "frameIcon", 2 },
			{ "colorAst", 3 },
			{ "colorCircle", 4 },
			{ "EquipmentColorAst", 5 },
			{ "equipFilter", 6 },
			{ "itemFilter", 7 },
			{ "rarityName", 8 }
		};
	}
}
