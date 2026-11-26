using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPcButtonHintTable : TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>
{
	protected override string tableName => "pc_button_hint";

	protected override string fingerprint => "e7e1252bcb83be40dbb6c508223c3975";

	protected override void ClearExtend()
	{
	}

	protected override TDPcButtonHint OnGenData(TDPcButtonHint data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "text", 1 },
			{ "type", 2 },
			{ "order", 3 }
		};
	}
}
