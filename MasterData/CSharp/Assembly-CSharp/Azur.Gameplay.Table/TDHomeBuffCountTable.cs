using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuffCountTable : TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>
{
	protected override string tableName => "home_buff_count";

	protected override string fingerprint => "cc7f15adc54f840ff8f26aeec6ffa725";

	protected override TDHomeBuffCount OnGenData(TDHomeBuffCount data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "buffId", 1 },
			{ "condition", 2 },
			{ "desc", 3 },
			{ "type", 4 }
		};
	}
}
