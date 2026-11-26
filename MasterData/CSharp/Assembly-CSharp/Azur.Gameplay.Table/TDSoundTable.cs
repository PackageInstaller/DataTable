using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoundTable : TDBaseTable<TDSoundTable, TDSound, int>
{
	protected override string tableName => "sound";

	protected override string fingerprint => "452736033a7dd1be60ee9a6218e4aeb4";

	protected override TDSound OnGenData(TDSound data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "soundList", 1 },
			{ "type", 2 },
			{ "db", 3 },
			{ "randomType", 4 },
			{ "isLoop", 5 }
		};
	}
}
