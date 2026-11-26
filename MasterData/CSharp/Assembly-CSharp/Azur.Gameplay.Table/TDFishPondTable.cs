using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishPondTable : TDBaseTable<TDFishPondTable, TDFishPond, int>
{
	protected override string tableName => "fish_pond";

	protected override string fingerprint => "8809bebfe0b00923b9918a359a166602";

	protected override void ClearExtend()
	{
	}

	protected override TDFishPond OnGenData(TDFishPond data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "fishPondName", 1 },
			{ "description", 2 },
			{ "fishGroup", 3 },
			{ "fishGroupTime", 4 },
			{ "cameraDistance", 5 },
			{ "cameraAngle", 6 },
			{ "cameraHeight", 7 },
			{ "mapId", 8 },
			{ "worldMapObject", 9 },
			{ "interactiveObject", 10 },
			{ "fishSalvaging", 11 },
			{ "fishEncounter", 12 },
			{ "fishSalvagingWeight", 13 },
			{ "fishEncounterWeight", 14 }
		};
	}
}
