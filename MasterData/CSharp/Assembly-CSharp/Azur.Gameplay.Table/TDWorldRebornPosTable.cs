using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldRebornPosTable : TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>
{
	protected override string tableName => "world_reborn_pos";

	protected override string fingerprint => "ceacfabd0c9bd6637205f2fcd0359580";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldRebornPos OnGenData(TDWorldRebornPos data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "sceneId", 2 },
			{ "position", 3 },
			{ "rotation", 4 },
			{ "actionList", 5 },
			{ "worldDiffRule", 6 },
			{ "extraConfig", 7 }
		};
	}
}
