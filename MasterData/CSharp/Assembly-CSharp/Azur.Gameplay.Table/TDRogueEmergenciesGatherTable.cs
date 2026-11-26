using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueEmergenciesGatherTable : TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>
{
	protected override string tableName => "rogue_emergencies_gather";

	protected override string fingerprint => "8712dd83803ad2cedb021a9d9e5c0f5f";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueEmergenciesGather OnGenData(TDRogueEmergenciesGather data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "gatherid", 1 },
			{ "charactertype", 2 },
			{ "charactername", 3 },
			{ "speechcontent", 4 },
			{ "action", 5 },
			{ "kiboemotion", 6 },
			{ "isselection", 7 },
			{ "jumpconfig", 8 },
			{ "nextcontenttype", 9 },
			{ "nextcontentid", 10 },
			{ "nextgatherid", 11 },
			{ "jumptext", 12 },
			{ "choiceicon", 13 }
		};
	}
}
