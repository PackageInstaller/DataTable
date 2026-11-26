using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuffTable : TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>
{
	protected override string tableName => "home_buff";

	protected override string fingerprint => "174d91058cab5c2c8ac3ba85d34bf1a0";

	protected override TDHomeBuff OnGenData(TDHomeBuff data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "algorithmType", 2 },
			{ "isTechnologyBuff", 3 },
			{ "isPetBuff", 4 },
			{ "isWorldBuff", 5 },
			{ "isIconographyBuff", 6 }
		};
	}
}
