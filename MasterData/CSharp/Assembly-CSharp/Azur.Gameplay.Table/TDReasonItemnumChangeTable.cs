using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDReasonItemnumChangeTable : TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>
{
	protected override string tableName => "reason_itemnum_change";

	protected override string fingerprint => "56dbef7b7ba606220e12dc764100942a";

	protected override TDReasonItemnumChange OnGenData(TDReasonItemnumChange data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "itemType", 1 },
			{ "itemSubtype", 2 },
			{ "form", 3 }
		};
	}
}
