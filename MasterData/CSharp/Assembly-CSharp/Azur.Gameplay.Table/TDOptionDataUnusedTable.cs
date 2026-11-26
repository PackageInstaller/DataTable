using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDOptionDataUnusedTable : TDBaseTable<TDOptionDataUnusedTable, TDOptionDataUnused, int>
{
	protected override string tableName => "optionData_unused";

	protected override string fingerprint => "038e39fc9ae08f6bdeca95d8501f9822";

	protected override TDOptionDataUnused OnGenData(TDOptionDataUnused data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "functionId", 1 },
			{ "isActive", 2 },
			{ "isShow", 3 },
			{ "optionclassification1", 4 },
			{ "optionclassification2", 5 },
			{ "optionclassification2Name", 6 },
			{ "optionName", 7 },
			{ "optionType", 8 },
			{ "optionPara2", 9 },
			{ "optionPara4", 10 },
			{ "optionPara6", 11 },
			{ "optionPara6mobile", 12 },
			{ "postpone", 13 },
			{ "defaultPara", 14 },
			{ "longpress", 15 },
			{ "changeImmediately", 16 },
			{ "allowChange", 17 },
			{ "buttonbindid", 18 },
			{ "clientType", 19 },
			{ "orderId", 20 }
		};
	}
}
