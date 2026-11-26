using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPamiLetterGroupTable : TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>
{
	protected override string tableName => "pami_letter_group";

	protected override string fingerprint => "6e6cfdbe7b54899bf5e3aec27c4356fb";

	protected override void ClearExtend()
	{
	}

	protected override TDPamiLetterGroup OnGenData(TDPamiLetterGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "categoryId", 1 },
			{ "heroId", 2 },
			{ "name", 3 },
			{ "icon", 4 }
		};
	}
}
