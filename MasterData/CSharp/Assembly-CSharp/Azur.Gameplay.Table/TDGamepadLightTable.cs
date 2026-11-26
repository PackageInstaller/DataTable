using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGamepadLightTable : TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>
{
	protected override string tableName => "gamepad_light";

	protected override string fingerprint => "bb967898ade153725711cc3f987d2767";

	protected override TDGamepadLight OnGenData(TDGamepadLight data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "curve", 1 },
			{ "color", 2 },
			{ "duration", 3 },
			{ "loop", 4 },
			{ "blend", 5 },
			{ "retrigger", 6 },
			{ "maxStackCount", 7 }
		};
	}
}
