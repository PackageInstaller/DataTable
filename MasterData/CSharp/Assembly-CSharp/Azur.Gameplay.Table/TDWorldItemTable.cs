using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldItemTable : TDBaseTable<TDWorldItemTable, TDWorldItem, int>
{
	protected override string tableName => "world_item";

	protected override string fingerprint => "03313d3c7a94a0988061ae5629a791e9";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldItem OnGenData(TDWorldItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(23)
		{
			{ "id", 0 },
			{ "resPath", 1 },
			{ "skillList", 2 },
			{ "skillBytesPath", 3 },
			{ "templateId", 4 },
			{ "overwriteId", 5 },
			{ "rewardHeight", 6 },
			{ "splitTypeList", 7 },
			{ "transToHash", 8 },
			{ "lodIndex", 9 },
			{ "splitType", 10 },
			{ "resMeshPathList", 11 },
			{ "resEffectPathList", 12 },
			{ "resPrefabPathList", 13 },
			{ "resBrgMeshAssetHashList", 14 },
			{ "resBrgMeshPathList", 15 },
			{ "resBrgMatAssetHashList", 16 },
			{ "resBrgMatPathList", 17 },
			{ "meshPath", 18 },
			{ "effectPath", 19 },
			{ "aabb", 20 },
			{ "streamixPrefabHash", 21 },
			{ "useVirtualState", 22 }
		};
	}
}
