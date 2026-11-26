using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleHitAnimTable : TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>
{
	protected override string tableName => "battle_hit_anim";

	protected override string fingerprint => "411474e1bf8a7cddb154a831d6c259ab";

	protected override TDBattleHitAnim OnGenData(TDBattleHitAnim data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "hitStartFrame", 1 },
			{ "hitHStartFrame", 2 },
			{ "hitAirStartFrame", 3 },
			{ "hitHAirStartFrame", 4 },
			{ "hitWaterStartFrame", 5 },
			{ "hitHWaterStartFrame", 6 },
			{ "breakStartFrame", 7 },
			{ "breakAirStartFrame", 8 },
			{ "breakWaterStartFrame", 9 },
			{ "breakLoopToStartFrame", 10 },
			{ "breakAirLoopToStartFrame", 11 },
			{ "breakWaterLoopToStartFrame", 12 }
		};
	}
}
