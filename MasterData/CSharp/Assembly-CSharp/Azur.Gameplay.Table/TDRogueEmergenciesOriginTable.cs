using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueEmergenciesOriginTable : TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>
{
	protected override string tableName => "rogue_emergencies_origin";

	protected override string fingerprint => "415aaa1def57ad8b21b02f206708affb";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueEmergenciesOrigin OnGenData(TDRogueEmergenciesOrigin data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "nextid", 1 },
			{ "gatherid", 2 },
			{ "gatherfirstid", 3 },
			{ "gathertitle", 4 },
			{ "type", 5 },
			{ "description", 6 },
			{ "CG", 7 },
			{ "HandBookImg", 8 }
		};
	}
}
