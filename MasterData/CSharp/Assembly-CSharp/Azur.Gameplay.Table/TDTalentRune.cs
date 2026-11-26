using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTalentRune
{
	public int rowOffset;

	public int id => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetInt(rowOffset, 0);

	public int runeItem => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetInt(rowOffset, 1);

	public int equipRuneThroughCoin => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> equipRuneCoin => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 3));

	public string equipRuneCost => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString equipRuneCostVStr => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 4);

	public string runeAttribute => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString runeAttributeVStr => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 5);

	public List<List<int>> runeSkill => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString runeTypeName => Singleton<TableMgr>.Instance.GetLangStr("talent_rune", TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 7));

	public string runeTypeEngName => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString runeTypeEngNameVStr => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetVString(rowOffset, 8);

	public int isDrop => TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDTalentRune left, TDTalentRune right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTalentRune left, TDTalentRune right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTalentRune? left, TDTalentRune? right)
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

	public static bool operator !=(TDTalentRune? left, TDTalentRune? right)
	{
		return !(left == right);
	}
}
