using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleMessageUnitpackTable : TDBaseTable<TDBattleMessageUnitpackTable, TDBattleMessageUnitpack, int>
{
	protected override string tableName => "battle_message_unitpack";

	protected override string fingerprint => "c63c19566d5368ee8c263771862ccc67";

	protected override TDBattleMessageUnitpack OnGenData(TDBattleMessageUnitpack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "character", 1 },
			{ "characterType", 2 },
			{ "triggerType", 3 },
			{ "triggerParameter", 4 },
			{ "triggerProbability", 5 },
			{ "blockTriggerDuration", 6 },
			{ "messageId", 7 },
			{ "messagePriority", 8 }
		};
	}
}
