using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiLetterTextTable : TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>
{
	protected override string tableName => "pami_letter_text";

	protected override string fingerprint => "59eab5ae586540b1416044cee3c8a41f";

	protected override void ClearExtend()
	{
	}

	protected override TDPamiLetterText OnGenData(TDPamiLetterText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "letterId", 1 },
			{ "recipient", 2 },
			{ "text", 3 },
			{ "sign", 4 },
			{ "reward", 5 },
			{ "pic", 6 },
			{ "voice", 7 },
			{ "time", 8 },
			{ "jumpId", 9 },
			{ "jumpText", 10 },
			{ "teamId", 11 },
			{ "isEnd", 12 }
		};
	}
}
