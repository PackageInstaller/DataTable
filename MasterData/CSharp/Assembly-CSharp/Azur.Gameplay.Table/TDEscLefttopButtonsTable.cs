using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEscLefttopButtonsTable : TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>
{
	protected override string tableName => "esc_lefttop_buttons";

	protected override string fingerprint => "4c3b66b4437e85dca5d2d18b38cb7fa4";

	protected override TDEscLefttopButtons OnGenData(TDEscLefttopButtons data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "icon", 1 },
			{ "bottomOrder", 2 },
			{ "comment", 3 }
		};
	}
}
