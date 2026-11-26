using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonCrisiscrusadeInfo
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString _name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade_info", TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetVString(rowOffset, 1));

	public int difficulty => TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] selectpic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString recommendlv => Singleton<TableMgr>.Instance.GetLangStr("dungeon_crisiscrusade_info", TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetVString(rowOffset, 5));

	public int level => TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDDungeonCrisiscrusadeInfo left, TDDungeonCrisiscrusadeInfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonCrisiscrusadeInfo left, TDDungeonCrisiscrusadeInfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonCrisiscrusadeInfo? left, TDDungeonCrisiscrusadeInfo? right)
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

	public static bool operator !=(TDDungeonCrisiscrusadeInfo? left, TDDungeonCrisiscrusadeInfo? right)
	{
		return !(left == right);
	}
}
