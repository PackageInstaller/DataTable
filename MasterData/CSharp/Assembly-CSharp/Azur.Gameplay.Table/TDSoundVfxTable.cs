using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoundVfxTable : TDBaseTable<TDSoundVfxTable, TDSoundVfx, int>
{
	protected override string tableName => "sound_vfx";

	protected override string fingerprint => "17ac11aa10d4fb9d619ef049a71f02cb";

	protected override TDSoundVfx OnGenData(TDSoundVfx data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "vfxPrefab", 1 },
			{ "sfxName", 2 }
		};
	}
}
