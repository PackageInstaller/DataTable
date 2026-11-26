using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTotemTable : TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>
{
	protected override string tableName => "home_totem";

	protected override string fingerprint => "f82f4d5fb91f193ecd7ca7825a94a021";

	public static bool GetTotemCfg(uint buildId, int lv, out TDHomeTotem cfg)
	{
		foreach (KeyValuePair<int, TDHomeTotem> item in TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance())
		{
			if (item.Value.build_id == buildId && item.Value.lv == lv)
			{
				cfg = item.Value;
				return true;
			}
		}
		cfg = default;
		return false;
	}

	protected override TDHomeTotem OnGenData(TDHomeTotem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "build_id", 1 },
			{ "lv", 2 },
			{ "material", 3 },
			{ "totem_icon", 4 },
			{ "desc_buff", 5 },
			{ "buff_Id", 6 },
			{ "buff_val", 7 },
			{ "desc_battle_info", 8 },
			{ "battle_info", 9 },
			{ "objId", 10 },
			{ "translate", 11 },
			{ "decorate_color", 12 },
			{ "desc_battle_info_01", 13 },
			{ "translate_01", 14 }
		};
	}
}
