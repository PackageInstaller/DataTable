using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyPropertyskillTable : TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>
{
	protected override string tableName => "enemy_propertyskill";

	protected override string fingerprint => "dd5a54d732192affa74518f63a9fdeb3";

	protected override TDEnemyPropertyskill OnGenData(TDEnemyPropertyskill data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "propertySkillName", 1 },
			{ "propertySkillDescribe", 2 },
			{ "propertySkillIcon", 3 },
			{ "elementId", 4 }
		};
	}
}
