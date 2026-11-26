using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishRodBuffTable : TDBaseTable<TDFishRodBuffTable, TDFishRodBuff, int>
{
	protected override string tableName => "fish_rod_buff";

	protected override string fingerprint => "610b3212b565891d79a9952af35db53a";

	protected override TDFishRodBuff OnGenData(TDFishRodBuff data, int rowOffset)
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
			{ "desc", 2 },
			{ "pondId", 3 }
		};
	}
}
