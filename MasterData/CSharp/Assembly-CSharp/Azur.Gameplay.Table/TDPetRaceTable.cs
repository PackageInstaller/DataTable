using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetRaceTable : TDBaseTable<TDPetRaceTable, TDPetRace, int>
{
	protected override string tableName => "pet_race";

	protected override string fingerprint => "630d94c5656905513e1d08b2b3e9470f";

	protected override void ClearExtend()
	{
	}

	protected override TDPetRace OnGenData(TDPetRace data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "ID", 0 },
			{ "raceType", 1 }
		};
	}
}
