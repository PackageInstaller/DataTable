using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGamepadLightCurveTable : TDBaseTable<TDGamepadLightCurveTable, TDGamepadLightCurve, int>
{
	protected override string tableName => "gamepad_light_curve";

	protected override string fingerprint => "5216ae71736900959caf6c9327ffbaba";

	protected override TDGamepadLightCurve OnGenData(TDGamepadLightCurve data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "path", 1 }
		};
	}
}
