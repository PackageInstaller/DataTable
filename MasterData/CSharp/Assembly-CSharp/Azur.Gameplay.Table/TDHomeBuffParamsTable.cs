using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuffParamsTable : TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>
{
	protected override string tableName => "home_buff_params";

	protected override string fingerprint => "f421f7b3788b3cb90b9215b85c41af9a";

	protected override TDHomeBuffParams OnGenData(TDHomeBuffParams data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "buffCondition", 1 },
			{ "buffConditionLogic", 2 },
			{ "buffParams", 3 },
			{ "buffId", 4 },
			{ "buffDes", 5 }
		};
	}
}
