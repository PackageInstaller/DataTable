using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDUiSoundsTable : TDBaseTable<TDUiSoundsTable, TDUiSounds, VString>
{
	protected override string tableName => "ui_sounds";

	protected override string fingerprint => "aa17739e4ce5f9629b593f1ce48c5f20";

	protected override TDUiSounds OnGenData(TDUiSounds data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "title", 0 },
			{ "type", 1 },
			{ "value", 2 },
			{ "_remark", 3 }
		};
	}
}
