using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleInfoDefaultTable : TDBaseTable<TDBattleInfoDefaultTable, TDBattleInfoDefault, int>
{
	protected override string tableName => "battle_info_default";

	protected override string fingerprint => "e61aea75390380f0acc4ee9b3bc7b9b6";

	protected override void ClearExtend()
	{
	}

	protected override TDBattleInfoDefault OnGenData(TDBattleInfoDefault data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "attrDefault", 1 }
		};
	}
}
