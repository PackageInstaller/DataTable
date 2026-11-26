using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTechnologyType
{
	public int rowOffset;

	public int categroy => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString technologyName => Singleton<TableMgr>.Instance.GetLangStr("home_technology_type", TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 1));

	public string english => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString englishVStr => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 2);

	public int expUpperLimit => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> expEfficiency => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 4));

	public int technologyCurrencyId => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] technologyCurrencyPageIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 6));

	public int technologyIcon => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] typeBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 8));

	public string nameBgColor => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString nameBgColorVStr => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 9);

	public string lvBgColor => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString lvBgColorVStr => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 10);

	public string[] iconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 11));

	public string lineColor => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString lineColorVStr => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 12);

	public string tabBgColor => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString tabBgColorVStr => TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 13);

	public string[] studySuccessBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 14));

	public string[] technologyExpBarIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance().GetVString(rowOffset, 15));

	public static bool operator ==(TDHomeTechnologyType left, TDHomeTechnologyType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTechnologyType left, TDHomeTechnologyType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTechnologyType? left, TDHomeTechnologyType? right)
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

	public static bool operator !=(TDHomeTechnologyType? left, TDHomeTechnologyType? right)
	{
		return !(left == right);
	}
}
