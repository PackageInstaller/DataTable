using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSceneModeTable : TDBaseTable<TDSceneModeTable, TDSceneMode, int>
{
	protected override string tableName => "scene_mode";

	protected override string fingerprint => "b9889485d7f090d159328b3f18a05bf3";

	protected override TDSceneMode OnGenData(TDSceneMode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "dungeonTypeId", 1 },
			{ "sceneTypeId", 2 },
			{ "isMultiPlay", 3 },
			{ "isTimeStop", 4 },
			{ "skipEnterBattleStory", 5 }
		};
	}
}
