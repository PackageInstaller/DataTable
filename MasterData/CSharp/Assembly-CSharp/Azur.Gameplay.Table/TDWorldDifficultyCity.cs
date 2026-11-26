using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldDifficultyCity
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetInt(rowOffset, 0);

	public int mapid => TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetInt(rowOffset, 1);

	public int difficultLv => TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_difficulty_city", TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 3));

	public List<LangString> modifierTitle => Singleton<TableMgr>.Instance.GetListLangStr("world_difficulty_city", TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("world_difficulty_city", TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 5));

	public string condition => TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString conditionVStr => TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 6);

	public List<int> dnaPoolList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> addPet => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] petAbilityTop => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDWorldDifficultyCity left, TDWorldDifficultyCity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDifficultyCity left, TDWorldDifficultyCity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDifficultyCity? left, TDWorldDifficultyCity? right)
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

	public static bool operator !=(TDWorldDifficultyCity? left, TDWorldDifficultyCity? right)
	{
		return !(left == right);
	}
}
