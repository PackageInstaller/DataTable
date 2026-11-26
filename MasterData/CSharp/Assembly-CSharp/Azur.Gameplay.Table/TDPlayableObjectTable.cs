using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayableObjectTable : TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>
{
	protected override string tableName => "playable_object";

	protected override string fingerprint => "1f6ca326efce7f94a7a9eabe80f17416";

	protected override TDPlayableObject OnGenData(TDPlayableObject data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "playableId", 1 },
			{ "objectId", 2 },
			{ "position", 3 },
			{ "rotation", 4 },
			{ "spawnerId", 5 },
			{ "expandId", 6 },
			{ "expandParams", 7 },
			{ "isDamageSource", 8 }
		};
	}
}
