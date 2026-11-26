using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNationsGroupTable : TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>
{
	protected override string tableName => "nations_group";

	protected override string fingerprint => "4a5e6a0dbabcf97c4afa62f908c44371";

	protected override TDNationsGroup OnGenData(TDNationsGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "groupID", 0 },
			{ "borhtposID", 1 },
			{ "groupName", 2 }
		};
	}
}
