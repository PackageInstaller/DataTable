using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMultiplayerBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public int typeId => TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("multiplayer_battle", TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetVString(rowOffset, 2));

	public int difficultyId => TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString difficultyName => Singleton<TableMgr>.Instance.GetLangStr("multiplayer_battle", TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetVString(rowOffset, 4));

	public int battleId => TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> monsterList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMultiplayerBattleTable, TDMultiplayerBattle, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDMultiplayerBattle left, TDMultiplayerBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMultiplayerBattle left, TDMultiplayerBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMultiplayerBattle? left, TDMultiplayerBattle? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDMultiplayerBattle? left, TDMultiplayerBattle? right)
	{
		return !(left == right);
	}
}
