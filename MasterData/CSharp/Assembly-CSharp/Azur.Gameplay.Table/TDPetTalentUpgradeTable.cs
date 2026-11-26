using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTalentUpgradeTable : TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>
{
	protected override string tableName => "pet_talent_upgrade";

	protected override string fingerprint => "83656f8a6d551f2b73079225a9f8b34e";

	protected override void ClearExtend()
	{
	}

	protected override TDPetTalentUpgrade OnGenData(TDPetTalentUpgrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "attrId", 1 },
			{ "InterA", 2 },
			{ "InterB", 3 },
			{ "kiboDuelInterA", 4 },
			{ "kiboDuelInterB", 5 },
			{ "level", 6 },
			{ "nextExpVal", 7 },
			{ "nextAttrVal", 8 }
		};
	}
}
