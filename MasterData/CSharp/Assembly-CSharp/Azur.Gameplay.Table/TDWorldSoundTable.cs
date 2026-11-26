using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldSoundTable : TDBaseTable<TDWorldSoundTable, TDWorldSound, int>
{
	protected override string tableName => "world_sound";

	protected override string fingerprint => "5de3f8f47ca9d720bad70af581c800ea";

	protected override TDWorldSound OnGenData(TDWorldSound data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "layerId", 1 },
			{ "walk", 2 },
			{ "run", 3 },
			{ "fall", 4 },
			{ "highFall", 5 },
			{ "dodge", 6 }
		};
	}
}
