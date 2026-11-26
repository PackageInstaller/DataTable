using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDComplainTypeTable : TDBaseTable<TDComplainTypeTable, TDComplainType, int>
{
	protected override string tableName => "complain_type";

	protected override string fingerprint => "e85f562afe24ae97df94b676099a1628";

	protected override TDComplainType OnGenData(TDComplainType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "reportEntryID", 1 },
			{ "isShow", 2 }
		};
	}
}
