using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTotem
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetInt(rowOffset, 0);

	public int build_id => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetInt(rowOffset, 1);

	public int lv => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetInt(rowOffset, 2);

	public string material => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString materialVStr => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 3);

	public List<string> totem_icon => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 4));

	public List<string> desc_buff => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> buff_Id => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 6));

	public List<List<int>> buff_val => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 7));

	public List<string> desc_battle_info => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> battle_info => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 9));

	public int objId => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetInt(rowOffset, 10);

	public string translate => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString translateVStr => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 11);

	public string decorate_color => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString decorate_colorVStr => TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 12);

	public List<LangString> desc_battle_info_01 => Singleton<TableMgr>.Instance.GetListLangStr("home_totem", TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 13));

	public LangString translate_01 => Singleton<TableMgr>.Instance.GetLangStr("home_totem", TDBaseTable<TDHomeTotemTable, TDHomeTotem, int>.GetInstance().GetVString(rowOffset, 14));

	public static bool operator ==(TDHomeTotem left, TDHomeTotem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTotem left, TDHomeTotem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTotem? left, TDHomeTotem? right)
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

	public static bool operator !=(TDHomeTotem? left, TDHomeTotem? right)
	{
		return !(left == right);
	}
}
