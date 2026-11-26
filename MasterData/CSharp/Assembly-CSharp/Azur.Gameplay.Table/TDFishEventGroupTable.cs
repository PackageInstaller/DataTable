using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishEventGroupTable : TDBaseTable<TDFishEventGroupTable, TDFishEventGroup, int>
{
	protected override string tableName => "fish_event_group";

	protected override string fingerprint => "a6856c77371ea378003659e05450227d";

	protected override TDFishEventGroup OnGenData(TDFishEventGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "salvagingId", 2 },
			{ "weight", 3 }
		};
	}
}
