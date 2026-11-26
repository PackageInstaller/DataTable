using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldBreakableOverwriteTable : TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>
{
	protected override string tableName => "world_breakable_overwrite";

	protected override string fingerprint => "04f79442d9528fe5d60d2eda1b7375a8";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldBreakableOverwrite OnGenData(TDWorldBreakableOverwrite data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(45)
		{
			{ "id", 0 },
			{ "speed", 1 },
			{ "duration", 2 },
			{ "amount", 3 },
			{ "useBlink", 4 },
			{ "blinkColor", 5 },
			{ "blinkRange", 6 },
			{ "mediaPack", 7 },
			{ "mediaPackAttack", 8 },
			{ "mediaPackOffset", 9 },
			{ "Gravity", 10 },
			{ "Shrink", 11 },
			{ "YForceSpeed", 12 },
			{ "MessChaos", 13 },
			{ "ForceMin", 14 },
			{ "ForceMax", 15 },
			{ "RForceMin", 16 },
			{ "RForceMax", 17 },
			{ "allStep", 18 },
			{ "AllBloodList", 19 },
			{ "AllWeaponDamage", 20 },
			{ "DisWeapon", 21 },
			{ "AdvWeapon", 22 },
			{ "canAttackCD", 23 },
			{ "EffectLoopName", 24 },
			{ "EffectHitName", 25 },
			{ "breakableType", 26 },
			{ "disElemental", 27 },
			{ "advElemental", 28 },
			{ "rightSkillId", 29 },
			{ "wrongSkillId", 30 },
			{ "param", 31 },
			{ "stringParam", 32 },
			{ "intParam", 33 },
			{ "boolParam", 34 },
			{ "toolTypeID", 35 },
			{ "ItemDistance", 36 },
			{ "AttackForceScale", 37 },
			{ "AttackYDelta", 38 },
			{ "mediaPackScale", 39 },
			{ "eatHp", 40 },
			{ "trackHud", 41 },
			{ "aoiType", 42 },
			{ "elementReward", 43 },
			{ "elementMedia", 44 }
		};
	}
}
