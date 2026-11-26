using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMultiplayerBattleTable : TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>
{
	protected override string tableName => "multiplayer_battle";

	protected override string fingerprint => "97c117a73ac5c09766ef490a59d2d734";

	protected override TDMultiplayerBattle OnGenData(TDMultiplayerBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "typeId", 1 },
			{ "typeName", 2 },
			{ "difficultyId", 3 },
			{ "difficultyName", 4 },
			{ "battleId", 5 },
			{ "monsterList", 6 }
		};
	}
}
