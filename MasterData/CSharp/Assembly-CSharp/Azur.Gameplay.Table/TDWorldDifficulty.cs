using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldDifficulty
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_difficulty", TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString modifierName => Singleton<TableMgr>.Instance.GetLangStr("world_difficulty", TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 2));

	public List<LangString> modifierTitle => Singleton<TableMgr>.Instance.GetListLangStr("world_difficulty", TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 3));

	public int taskId => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString note => Singleton<TableMgr>.Instance.GetLangStr("world_difficulty", TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] imgForeground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] imgBackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetVString(rowOffset, 7));

	public int lockstargift => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 8);

	public int lockskill => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 9);

	public int lockSoulEssence => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 10);

	public int lockpet => TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDWorldDifficulty left, TDWorldDifficulty right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDifficulty left, TDWorldDifficulty right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDifficulty? left, TDWorldDifficulty? right)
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

	public static bool operator !=(TDWorldDifficulty? left, TDWorldDifficulty? right)
	{
		return !(left == right);
	}
}
