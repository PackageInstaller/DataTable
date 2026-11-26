using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDIllustratedhandbookMain
{
	public int rowOffset;

	public int areaId => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetInt(rowOffset, 0);

	public int sortID => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString areaName => Singleton<TableMgr>.Instance.GetLangStr("illustratedhandbook_main", TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString _note => Singleton<TableMgr>.Instance.GetLangStr("illustratedhandbook_main", TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 3));

	public int isLock => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetInt(rowOffset, 4);

	public string icon => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString iconVStr => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 5);

	public string page => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString pageVStr => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 6);

	public string color => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString colorVStr => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 7);

	public string words => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString wordsVStr => TDBaseTable<TDIllustratedhandbookMainTable, TDIllustratedhandbookMain, int>.GetInstance().GetVString(rowOffset, 8);

	public static bool operator ==(TDIllustratedhandbookMain left, TDIllustratedhandbookMain right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIllustratedhandbookMain left, TDIllustratedhandbookMain right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIllustratedhandbookMain? left, TDIllustratedhandbookMain? right)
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

	public static bool operator !=(TDIllustratedhandbookMain? left, TDIllustratedhandbookMain? right)
	{
		return !(left == right);
	}
}
