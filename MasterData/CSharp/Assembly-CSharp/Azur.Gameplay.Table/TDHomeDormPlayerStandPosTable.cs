using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormPlayerStandPosTable : TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>
{
	protected override string tableName => "home_dorm_playerStandPos";

	protected override string fingerprint => "5851632fd51262421ab941fc4b459a0f";

	protected override TDHomeDormPlayerStandPos OnGenData(TDHomeDormPlayerStandPos data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "playerPosOffset", 1 },
			{ "playerEulerOffset", 2 },
			{ "cameraVerticalPov", 3 }
		};
	}
}
