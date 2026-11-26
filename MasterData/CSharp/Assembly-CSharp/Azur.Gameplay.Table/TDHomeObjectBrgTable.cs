using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeObjectBrgTable : TDBaseTable<TDHomeObjectBrgTable, TDHomeObjectBrg, int>
{
	protected override string tableName => "home_object_brg";

	protected override string fingerprint => "81ea05cb0301cc0f465824cae230645c";

	protected override TDHomeObjectBrg OnGenData(TDHomeObjectBrg data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "objName", 1 },
			{ "resBrgMeshAssetHashList", 2 },
			{ "resBrgMeshPathList", 3 },
			{ "resBrgMatAssetHashList", 4 },
			{ "resBrgMatPathList", 5 }
		};
	}
}
