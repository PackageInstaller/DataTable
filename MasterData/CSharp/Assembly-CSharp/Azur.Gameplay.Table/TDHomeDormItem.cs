using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeDormItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_item", TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString itemDesc => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_item", TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetVString(rowOffset, 4));

	public int rarity => TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetInt(rowOffset, 5);

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("home_dorm_item", TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetVString(rowOffset, 6));

	public int skinBuyWay => TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] dormItemGetBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetInstance().GetVString(rowOffset, 8));

	public int GetSkinBuyWay()
	{
		return ReviewModeTableHelper.GetInt(40, "skinBuyWay", skinBuyWay);
	}

	public static bool operator ==(TDHomeDormItem left, TDHomeDormItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormItem left, TDHomeDormItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormItem? left, TDHomeDormItem? right)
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

	public static bool operator !=(TDHomeDormItem? left, TDHomeDormItem? right)
	{
		return !(left == right);
	}
}
