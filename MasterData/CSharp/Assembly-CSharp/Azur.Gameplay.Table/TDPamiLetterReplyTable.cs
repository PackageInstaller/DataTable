using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiLetterReplyTable : TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>
{
	protected override string tableName => "pami_letter_reply";

	protected override string fingerprint => "9636090308bdfaf55b9a52f385258544";

	protected override void ClearExtend()
	{
	}

	protected override TDPamiLetterReply OnGenData(TDPamiLetterReply data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "choiceTitle", 2 },
			{ "recipient", 3 },
			{ "text", 4 },
			{ "sign", 5 },
			{ "pic", 6 },
			{ "textId", 7 }
		};
	}
}
