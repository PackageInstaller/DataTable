using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldInteractTable : TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>
{
	protected override string tableName => "world_interact";

	protected override string fingerprint => "0cb3ee115cf530ef017b76d56bf68c49";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldInteract OnGenData(TDWorldInteract data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "desc", 1 },
			{ "icon", 2 },
			{ "interactRange", 3 },
			{ "interactLeaveRange", 4 },
			{ "interactAngle", 5 },
			{ "interactHeroAngle", 6 },
			{ "interactCond", 7 },
			{ "interactAction", 8 },
			{ "interactSE", 9 },
			{ "relatedHuds", 10 },
			{ "leaveInteract", 11 },
			{ "abilityPath", 12 },
			{ "battleInteract", 13 },
			{ "interactEffectType", 14 },
			{ "priority", 15 },
			{ "stroke", 16 },
			{ "interactCD", 17 },
			{ "animName", 18 },
			{ "showcondition", 19 }
		};
	}
}
