using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTutorialTypeTable : TDBaseTable<TDTutorialTypeTable, TDTutorialType, int>
{
	protected override string tableName => "tutorial_type";

	protected override string fingerprint => "c58417efb5a743f2d8e53e1caedcd0fd";

	protected override TDTutorialType OnGenData(TDTutorialType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 }
		};
	}
}
