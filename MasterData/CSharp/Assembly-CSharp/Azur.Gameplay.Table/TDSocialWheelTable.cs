using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSocialWheelTable : TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>
{
	protected override string tableName => "social_wheel";

	protected override string fingerprint => "b5f6ff21393e4072559f774cea6be6b3";

	protected override void ClearExtend()
	{
	}

	protected override TDSocialWheel OnGenData(TDSocialWheel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "action", 3 },
			{ "social_emotion", 4 },
			{ "lock_type", 5 },
			{ "icon", 6 },
			{ "unlock", 7 },
			{ "state", 8 }
		};
	}
}
