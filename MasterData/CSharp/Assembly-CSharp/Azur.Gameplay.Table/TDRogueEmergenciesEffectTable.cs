using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueEmergenciesEffectTable : TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>
{
	protected override string tableName => "rogue_emergencies_effect";

	protected override string fingerprint => "c057335016a16fff44775d6c134ef467";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueEmergenciesEffect OnGenData(TDRogueEmergenciesEffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "effectcasegroup", 2 }
		};
	}
}
