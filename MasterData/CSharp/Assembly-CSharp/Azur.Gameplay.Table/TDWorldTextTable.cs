using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldTextTable : TDBaseTable<TDWorldTextTable, TDWorldText, int>
{
	protected override string tableName => "world_text";

	protected override string fingerprint => "716b7b5811164682a92754a09282887a";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldText OnGenData(TDWorldText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "text", 1 },
			{ "VoiceEventId", 2 },
			{ "VoiceNpcType", 3 },
			{ "VoiceNpcId", 4 }
		};
	}
}
