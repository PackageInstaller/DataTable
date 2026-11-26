using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelTemplateTable : TDBaseTable<TDKiboDuelTemplateTable, TDKiboDuelTemplate, int>
{
	protected override string tableName => "kibo_duel_template";

	protected override string fingerprint => "7c4ea61b9a9fddc76e3c123ac3957885";

	protected override void ClearExtend()
	{
	}

	protected override TDKiboDuelTemplate OnGenData(TDKiboDuelTemplate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "kiboBaseAttribute", 1 },
			{ "toweratk", 2 }
		};
	}
}
