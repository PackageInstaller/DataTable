using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayerAvatarTable : TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>
{
	protected override string tableName => "player_avatar";

	protected override string fingerprint => "5ae9e7eece62bbca91924eaea0670f26";

	protected override TDPlayerAvatar OnGenData(TDPlayerAvatar data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "heroid", 1 },
			{ "prefab_path", 2 },
			{ "playable_path", 3 },
			{ "animate_template_path", 4 }
		};
	}
}
