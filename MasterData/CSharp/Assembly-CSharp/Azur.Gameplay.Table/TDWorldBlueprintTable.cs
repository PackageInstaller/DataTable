using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldBlueprintTable : TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>
{
	protected override string tableName => "world_blueprint";

	protected override string fingerprint => "0adc1916d588c9d199ff48b2219a485f";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldBlueprint OnGenData(TDWorldBlueprint data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "path", 1 },
			{ "param", 2 },
			{ "stringParam", 3 },
			{ "intParam", 4 },
			{ "boolParam", 5 },
			{ "collisionType", 6 },
			{ "paramTemplate", 7 }
		};
	}
}
