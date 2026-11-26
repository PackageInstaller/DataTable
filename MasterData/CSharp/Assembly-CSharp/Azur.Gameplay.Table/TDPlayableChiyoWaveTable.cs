using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayableChiyoWaveTable : TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>
{
	protected override string tableName => "playable_chiyo_wave";

	protected override string fingerprint => "c8d20dad92b49539a6263ccfa5501c0b";

	protected override TDPlayableChiyoWave OnGenData(TDPlayableChiyoWave data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "sectorCount", 1 },
			{ "baffleRatio", 2 },
			{ "noBaffleIndex", 3 },
			{ "baffleType", 4 },
			{ "maxRotateVelocity", 5 },
			{ "deltaAngleRatio", 6 },
			{ "rotateDeltaVelocity", 7 },
			{ "reboundDeltaVelocity", 8 },
			{ "reboundStayTime", 9 },
			{ "gravityDirectionAngle", 10 },
			{ "gravityDeltaVelocity", 11 },
			{ "maxVelocity", 12 },
			{ "dragDeltaVelocity", 13 }
		};
	}
}
