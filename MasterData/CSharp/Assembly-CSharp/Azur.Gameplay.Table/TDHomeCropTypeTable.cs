using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeCropTypeTable : TDBaseTable<TDHomeCropTypeTable, TDHomeCropType, int>
{
	protected override string tableName => "home_crop_type";

	protected override string fingerprint => "df1a6262839cf8d47889fd7b89ccd451";

	protected override TDHomeCropType OnGenData(TDHomeCropType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "cropType", 1 }
		};
	}
}
