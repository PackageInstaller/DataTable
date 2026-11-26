using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSocialWhellTable : TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>
{
	protected override string tableName => "social_whell";

	protected override string fingerprint => "f81a40594562fbdcbae1505833203ef9";

	protected override TDSocialWhell OnGenData(TDSocialWhell data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "resource", 3 },
			{ "lock_type", 4 },
			{ "Icon", 5 },
			{ "unlock", 6 },
			{ "state", 7 }
		};
	}
}
