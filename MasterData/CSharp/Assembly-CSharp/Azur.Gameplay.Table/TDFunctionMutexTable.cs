using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFunctionMutexTable : TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>
{
	protected override string tableName => "function_mutex";

	protected override string fingerprint => "46ed2339b67ed10f676fd34f80c749e1";

	protected override TDFunctionMutex OnGenData(TDFunctionMutex data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "blockedTipKey", 2 }
		};
	}
}
