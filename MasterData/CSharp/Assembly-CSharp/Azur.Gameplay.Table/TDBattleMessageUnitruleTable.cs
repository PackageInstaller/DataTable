using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleMessageUnitruleTable : TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>
{
	protected override string tableName => "battle_message_unitrule";

	protected override string fingerprint => "fb7040853ac236df1258b848bb3262dd";

	protected override void ClearExtend()
	{
	}

	protected override TDBattleMessageUnitrule OnGenData(TDBattleMessageUnitrule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "ruleType", 1 },
			{ "eventType", 2 },
			{ "eventParameter", 3 },
			{ "triggerProbability", 4 },
			{ "blockTriggerDuration", 5 },
			{ "messageTagType", 6 },
			{ "messageTag", 7 },
			{ "messageGroup", 8 },
			{ "messageId", 9 },
			{ "messageType", 10 },
			{ "messageTime", 11 },
			{ "priority", 12 }
		};
	}
}
