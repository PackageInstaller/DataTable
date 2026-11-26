using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPlayercardDress
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 2));

	public int defaultComponent => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 3);

	public int customize => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 4);

	public int countAvailable => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString itemName => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 9));

	public int rarity => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 10);

	public int maxNum => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 11);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] profilepic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] framepic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 14));

	public List<List<string>> numRes => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 15));

	public LangString txt => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 16));

	public int show => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 18));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("playercard_dress", TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 19));

	public string[] previewPaintingPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 20));

	public string[] previewStartingAnimation => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 21));

	public string[] previewFrameName => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetVString(rowOffset, 22));

	public bool previewHideBg => TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetInstance().GetBool(rowOffset, 23);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(26, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(26, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDPlayercardDress left, TDPlayercardDress right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayercardDress left, TDPlayercardDress right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayercardDress? left, TDPlayercardDress? right)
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

	public static bool operator !=(TDPlayercardDress? left, TDPlayercardDress? right)
	{
		return !(left == right);
	}
}
