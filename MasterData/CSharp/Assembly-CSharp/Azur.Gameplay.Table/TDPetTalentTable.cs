using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTalentTable : TDBaseTable<TDPetTalentTable, TDPetTalent, int>
{
	protected override string tableName => "pet_talent";

	protected override string fingerprint => "4d71a1329a7e4fe3829cfac593ed10e7";

	protected override TDPetTalent OnGenData(TDPetTalent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "grade", 1 },
			{ "pixelIcon", 2 },
			{ "icon", 3 },
			{ "nameBg", 4 },
			{ "petPixelBase", 5 },
			{ "filterContentId", 6 }
		};
	}
}
