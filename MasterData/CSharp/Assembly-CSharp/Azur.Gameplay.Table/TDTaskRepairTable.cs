using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskRepairTable : TDBaseTable<TDTaskRepairTable, TDTaskRepair, int>
{
	protected override string tableName => "task_repair";

	protected override string fingerprint => "18a091edbbe295a17af144c8f3309192";

	protected override TDTaskRepair OnGenData(TDTaskRepair data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "borthposid", 1 },
			{ "returnnewmark", 2 }
		};
	}
}
