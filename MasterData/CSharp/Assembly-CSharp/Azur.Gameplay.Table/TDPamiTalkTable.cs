using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiTalkTable : TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>
{
	protected override string tableName => "pami_talk";

	protected override string fingerprint => "1f41194c0cb3af267978d0258a4dcf14";

	protected override void ClearExtend()
	{
	}

	protected override TDPamiTalk OnGenData(TDPamiTalk data, int rowOffset)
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
			{ "order", 2 },
			{ "weight", 3 },
			{ "startTime", 4 },
			{ "endTime", 5 },
			{ "text", 6 },
			{ "desc", 7 }
		};
	}
}
