using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetFeatureTable : TDBaseTable<TDPetFeatureTable, TDPetFeature, int>
{
	protected override string tableName => "pet_feature";

	protected override string fingerprint => "e80424197f75a2cefe380e7c9ef0d7a7";

	protected override void ClearExtend()
	{
	}

	protected override TDPetFeature OnGenData(TDPetFeature data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "feature", 1 }
		};
	}
}
