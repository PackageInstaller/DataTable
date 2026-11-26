using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUnitPropertyTable : TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>
{
	protected override string tableName => "unit_property";

	protected override string fingerprint => "bfaee9ca8ebbb0a8bc2fb05493ec1a87";

	protected override void ClearExtend()
	{
	}

	protected override TDUnitProperty OnGenData(TDUnitProperty data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "baseAttributeId", 1 },
			{ "behavior", 2 },
			{ "confrontDistance", 3 },
			{ "avoidnessHeatLevel", 4 },
			{ "avoidnessHeatDecayRate", 5 },
			{ "flashRate", 6 },
			{ "followId", 7 },
			{ "paramFloat", 8 },
			{ "paramStr", 9 },
			{ "paramInt", 10 },
			{ "paramBool", 11 }
		};
	}
}
