using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWeaponLevelTable : TDBaseTable<TDWeaponLevelTable, TDWeaponLevel, int>
{
	protected override string tableName => "weapon_level";

	protected override string fingerprint => "e095228b89c992503b2d79db011975db";

	protected override TDWeaponLevel OnGenData(TDWeaponLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "lv", 0 },
			{ "exp", 1 },
			{ "exp_all", 2 }
		};
	}
}
