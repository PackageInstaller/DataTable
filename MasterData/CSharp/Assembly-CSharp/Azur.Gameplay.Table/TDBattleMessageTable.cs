using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleMessageTable : TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>
{
	protected override string tableName => "battle_message";

	protected override string fingerprint => "c551888eda29f8713b86ff4e603f631f";

	protected override void ClearExtend()
	{
	}

	protected override TDBattleMessage OnGenData(TDBattleMessage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "character", 1 },
			{ "characterType", 2 },
			{ "messageType", 3 },
			{ "dialogueId", 4 },
			{ "messageTime", 5 }
		};
	}
}
