using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldSceneLayerTable : TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>
{
	protected override string tableName => "world_scene_layer";

	protected override string fingerprint => "d03d0c0139df2aa68aed3f29a016a975";

	protected override TDWorldSceneLayer OnGenData(TDWorldSceneLayer data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "cityId", 1 },
			{ "sceneLayer", 2 },
			{ "appearCond", 3 },
			{ "disappearCond", 4 }
		};
	}
}
