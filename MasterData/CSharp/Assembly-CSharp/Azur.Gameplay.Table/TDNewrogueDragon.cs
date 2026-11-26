using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNewrogueDragon
{
	public int rowOffset;

	public int id => TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetInt(rowOffset, 0);

	public string _common => TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString _commonVStr => TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("newrogue_dragon", TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 2));

	public int quality => TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> needCarpTypeNum => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString simpleDesc => Singleton<TableMgr>.Instance.GetLangStr("newrogue_dragon", TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString fullDesc => Singleton<TableMgr>.Instance.GetLangStr("newrogue_dragon", TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] littleicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] bigicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetVString(rowOffset, 8));

	public int buffid => TDBaseTable<TDNewrogueDragonTable, TDNewrogueDragon, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDNewrogueDragon left, TDNewrogueDragon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNewrogueDragon left, TDNewrogueDragon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNewrogueDragon? left, TDNewrogueDragon? right)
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

	public static bool operator !=(TDNewrogueDragon? left, TDNewrogueDragon? right)
	{
		return !(left == right);
	}
}
