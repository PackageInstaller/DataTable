using System.Collections.Generic;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDWorldBreakableTemplateTable : TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>
{
	protected override string tableName => "world_breakable_template";

	protected override string fingerprint => "59c2020f83e1c606a8d84032537ac142";

	public static void GetStringDataList(string dataParam, List<int> result)
	{
		if (result != null)
		{
			dataParam.ToListIntCustom(ref result, '_');
		}
	}

	protected override TDWorldBreakableTemplate OnGenData(TDWorldBreakableTemplate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(43)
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
			{ "aoiType", 42 }
		};
	}
}
