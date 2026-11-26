using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTutorialActivityTable : TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>
{
	protected override string tableName => "tutorial_activity";

	protected override string fingerprint => "410ca3ea8b827ceac0d0ff0e81eafc82";

	protected override TDTutorialActivity OnGenData(TDTutorialActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "tutorialTypeId", 1 },
			{ "isDefault", 2 },
			{ "tutorialName", 3 },
			{ "guidePicId", 4 }
		};
	}
}
