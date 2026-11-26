using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeropetInterimGroupTable : TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>
{
	protected override string tableName => "heropet_interim_group";

	protected override string fingerprint => "581d82ed57bd3211195b99f1e2de28cc";

	protected override TDHeropetInterimGroup OnGenData(TDHeropetInterimGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "force", 1 },
			{ "hero_id", 2 },
			{ "pet_id", 3 },
			{ "control", 4 }
		};
	}
}
