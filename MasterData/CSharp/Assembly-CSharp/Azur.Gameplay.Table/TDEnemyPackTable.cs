using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyPackTable : TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>
{
	protected override string tableName => "enemy_pack";

	protected override string fingerprint => "49f8a37bf5a69160feda3e4e3fd3237d";

	protected override void ClearExtend()
	{
	}

	protected override TDEnemyPack OnGenData(TDEnemyPack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "enemyId", 1 },
			{ "ECampType", 2 },
			{ "levelPolicy", 3 },
			{ "levelParameter", 4 },
			{ "levelAreaParameter", 5 },
			{ "templateID", 6 },
			{ "slotTag", 7 },
			{ "dropId", 8 },
			{ "levelStepDrop", 9 },
			{ "uncatchableType", 10 },
			{ "RefreshLimitType", 11 },
			{ "levelpressureType", 12 },
			{ "specialCreateType", 13 },
			{ "bornElement", 14 },
			{ "propertyId", 15 },
			{ "fixPropertySkillList", 16 },
			{ "randPropertySkillCount", 17 },
			{ "randPropertySkillList", 18 },
			{ "worldDifDrop", 19 },
			{ "EnableDynamicToughness", 20 },
			{ "Nmax", 21 },
			{ "ResetPolicy", 22 },
			{ "LogDynamicToughness", 23 }
		};
	}
}
