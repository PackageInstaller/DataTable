using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEntityTipsTable : TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>
{
	protected override string tableName => "world_entity_tips";

	protected override string fingerprint => "ba09a69898e5b410c70224fde663147f";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldEntityTips OnGenData(TDWorldEntityTips data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "resourcePath", 1 },
			{ "scanDuration", 2 },
			{ "floorRange", 3 },
			{ "airRange", 4 }
		};
	}
}
