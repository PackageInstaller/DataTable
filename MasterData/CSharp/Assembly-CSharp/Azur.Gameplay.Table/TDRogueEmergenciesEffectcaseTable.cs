using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueEmergenciesEffectcaseTable : TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>
{
	protected override string tableName => "rogue_emergencies_effectcase";

	protected override string fingerprint => "d167b4682306d68526e2a4f1024ac71d";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueEmergenciesEffectcase OnGenData(TDRogueEmergenciesEffectcase data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "effectcasetype", 1 },
			{ "effectcasepara", 2 }
		};
	}
}
