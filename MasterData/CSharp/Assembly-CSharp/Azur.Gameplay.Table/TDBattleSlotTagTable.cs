using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleSlotTagTable : TDBaseTable<TDBattleSlotTagTable, TDBattleSlotTag, int>
{
	protected override string tableName => "battle_slot_tag";

	protected override string fingerprint => "954d0ca8ffabfc6ab995a83660cd70a1";

	protected override TDBattleSlotTag OnGenData(TDBattleSlotTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "tagValue", 1 },
			{ "tagName", 2 }
		};
	}
}
