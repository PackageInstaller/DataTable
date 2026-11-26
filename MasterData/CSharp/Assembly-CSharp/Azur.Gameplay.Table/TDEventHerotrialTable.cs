using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEventHerotrialTable : TDBaseTable<TDEventHerotrialTable, TDEventHerotrial, int>
{
	protected override string tableName => "event_herotrial";

	protected override string fingerprint => "dbd801f5a8070fd26fd0820cdad339ac";

	protected override TDEventHerotrial OnGenData(TDEventHerotrial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "eventName", 1 },
			{ "trailId", 2 }
		};
	}
}
