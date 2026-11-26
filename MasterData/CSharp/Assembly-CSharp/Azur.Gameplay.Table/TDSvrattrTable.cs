using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDSvrattrTable : TDBaseTable<TDSvrattrTable, TDSvrattr, VString>
{
	protected override string tableName => "svrattr";

	protected override string fingerprint => "c0828adf47009f3da7f7eb6acbd891e6";

	protected override TDSvrattr OnGenData(TDSvrattr data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "AttrId", 0 },
			{ "type", 1 },
			{ "AttrVal", 2 },
			{ "Max", 3 }
		};
	}
}
