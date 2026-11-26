using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSituationSceneTable : TDBaseTable<TDSituationSceneTable, TDSituationScene, int>
{
	protected override string tableName => "situation_scene";

	protected override string fingerprint => "6187aa176bd6ff1afdd4fd63717c9397";

	protected override TDSituationScene OnGenData(TDSituationScene data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "scenesName", 1 },
			{ "SceneResource", 2 },
			{ "SceneIcon", 3 },
			{ "unlock", 4 }
		};
	}
}
