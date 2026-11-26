using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotographTextTable : TDBaseTable<TDPhotographTextTable, TDPhotographText, int>
{
	protected override string tableName => "photograph_text";

	protected override string fingerprint => "8f65effd28a4b66f905630822525a7f7";

	protected override TDPhotographText OnGenData(TDPhotographText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "textColor", 1 },
			{ "text", 2 }
		};
	}
}
