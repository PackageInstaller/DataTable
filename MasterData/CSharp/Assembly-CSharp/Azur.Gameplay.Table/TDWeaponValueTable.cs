using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWeaponValueTable : TDBaseTable<TDWeaponValueTable, TDWeaponValue, int>
{
	protected override string tableName => "weapon_value";

	protected override string fingerprint => "35f300f38edef18ebcc779a601462700";

	protected override TDWeaponValue OnGenData(TDWeaponValue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "baseAttribute", 1 }
		};
	}
}
