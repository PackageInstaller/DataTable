using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEnemyDebugFormationTimeTable : TDBaseTable<TDEnemyDebugFormationTimeTable, TDEnemyDebugFormationTime, int>
{
	protected override string tableName => "enemy_debug_formation_time";

	protected override string fingerprint => "e9d36f24407a05513f64e74d6f135443";

	protected override void ClearExtend()
	{
	}

	protected override TDEnemyDebugFormationTime OnGenData(TDEnemyDebugFormationTime data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "time", 1 }
		};
	}
}
