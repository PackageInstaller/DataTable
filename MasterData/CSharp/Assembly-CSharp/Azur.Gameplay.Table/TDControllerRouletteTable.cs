using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDControllerRouletteTable : TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>
{
	protected override string tableName => "controller_roulette";

	protected override string fingerprint => "8f26bb9db6668f15ef0933465935fbf4";

	protected override TDControllerRoulette OnGenData(TDControllerRoulette data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "owner_roulette", 1 },
			{ "type", 2 },
			{ "name", 3 },
			{ "icon", 4 },
			{ "shortcut_key", 5 },
			{ "target_page", 6 },
			{ "default_wheel_slot", 7 },
			{ "system_enum", 8 }
		};
	}
}
