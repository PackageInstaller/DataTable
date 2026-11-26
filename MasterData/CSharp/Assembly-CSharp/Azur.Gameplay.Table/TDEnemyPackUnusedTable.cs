using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyPackUnusedTable : TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>
{
	protected override string tableName => "enemy_pack_unused";

	protected override string fingerprint => "543f8fbb7781a361e202eb96301a648c";

	protected override TDEnemyPackUnused OnGenData(TDEnemyPackUnused data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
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
			{ "levelpressureType", 11 },
			{ "specialCreateType", 12 },
			{ "bornElement", 13 },
			{ "propertyId", 14 },
			{ "fixPropertySkillList", 15 },
			{ "randPropertySkillCount", 16 },
			{ "randPropertySkillList", 17 },
			{ "worldDifDrop", 18 }
		};
	}
}
