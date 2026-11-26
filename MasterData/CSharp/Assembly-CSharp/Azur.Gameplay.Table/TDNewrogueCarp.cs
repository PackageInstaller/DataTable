using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNewrogueCarp
{
	public int rowOffset;

	public int id => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 1);

	public int levelupID => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 2);

	public string _common => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString _commonVStr => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("newrogue_carp", TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 4));

	public int type => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 5);

	public int sect => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 6);

	public int quality => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString simpleDesc => Singleton<TableMgr>.Instance.GetLangStr("newrogue_carp", TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString fullDesc => Singleton<TableMgr>.Instance.GetLangStr("newrogue_carp", TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] littleicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] bigicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetVString(rowOffset, 11));

	public int buffid => TDBaseTable<TDNewrogueCarpTable, TDNewrogueCarp, int>.GetInstance().GetInt(rowOffset, 12);

	public static bool operator ==(TDNewrogueCarp left, TDNewrogueCarp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNewrogueCarp left, TDNewrogueCarp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNewrogueCarp? left, TDNewrogueCarp? right)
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

	public static bool operator !=(TDNewrogueCarp? left, TDNewrogueCarp? right)
	{
		return !(left == right);
	}
}
