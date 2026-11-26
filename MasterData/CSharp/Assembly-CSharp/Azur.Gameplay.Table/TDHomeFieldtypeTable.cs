using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeFieldtypeTable : TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>
{
	protected override string tableName => "home_fieldtype";

	protected override string fingerprint => "8f8be72bff93e6bab538836555d30004";

	public static TDHomeFieldtype GetDataByBuildId(int buildId)
	{
		foreach (KeyValuePair<int, TDHomeFieldtype> item in TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance())
		{
			TDHomeFieldtype value = item.Value;
			if (value.homeBuildingId == buildId)
			{
				return value;
			}
		}
		return default;
	}

	protected override TDHomeFieldtype OnGenData(TDHomeFieldtype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "typeName", 1 },
			{ "homeBuildingId", 2 },
			{ "waterMax", 3 },
			{ "waterTime", 4 }
		};
	}
}
