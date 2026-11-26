using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormFurnitureInteractpointTable : TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>
{
	protected override string tableName => "home_dorm_furniture_interactpoint";

	protected override string fingerprint => "2dd7eb1aff6b60c42d15cd197f5531b0";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeDormFurnitureInteractpoint OnGenData(TDHomeDormFurnitureInteractpoint data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "collider", 2 },
			{ "interactAnimateName", 3 },
			{ "furnitureInteractMontageName", 4 },
			{ "blackin", 5 },
			{ "blackout", 6 },
			{ "clickText", 7 },
			{ "drawMaxText", 8 },
			{ "fragid", 9 },
			{ "stockingFragId", 10 },
			{ "startStockingFragId", 11 },
			{ "lastStockingFragId", 12 },
			{ "endStocking", 13 }
		};
	}
}
