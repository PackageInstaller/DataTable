using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoundUiTable : TDBaseTable<TDSoundUiTable, TDSoundUi, int>
{
	protected override string tableName => "sound_ui";

	protected override string fingerprint => "f283f316e32c3c95296036b82c9a1157";

	protected override TDSoundUi OnGenData(TDSoundUi data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "uiEvent", 1 },
			{ "soundId", 2 }
		};
	}
}
