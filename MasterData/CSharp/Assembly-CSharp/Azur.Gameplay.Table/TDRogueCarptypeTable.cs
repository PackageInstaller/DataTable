using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueCarptypeTable : TDBaseTable<TDRogueCarptypeTable, TDRogueCarptype, int>
{
	protected override string tableName => "rogue_carptype";

	protected override string fingerprint => "98c4c1e8c009db4ffa7b35ca3df55ecb";

	protected override void ClearExtend()
	{
	}

	protected override TDRogueCarptype OnGenData(TDRogueCarptype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "littleicon", 1 }
		};
	}
}
