using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTipsTable : TDBaseTable<TDTipsTable, TDTips, int>
{
	protected override string tableName => "tips";

	protected override string fingerprint => "443ae0ab74a1f3971873a771a6f68128";

	protected override TDTips OnGenData(TDTips data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "sceneId", 2 }
		};
	}
}
