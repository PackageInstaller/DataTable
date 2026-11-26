using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeLaborType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 2));

	public List<LangString> desc => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 3));

	public List<LangString> descDetail => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 4));

	public List<string> laborParameter => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> homeBuffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 6));

	public int parameter => TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetInt(rowOffset, 7);

	public List<List<int>> buff_parameter => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<string>> buildingIconPetSize4 => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> buildingNamePetSize4 => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 10));

	public List<List<string>> buildingIconPetSize3 => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 11));

	public List<LangString> buildingNamePetSize3 => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<string>> buildingIconPetSize2 => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 13));

	public List<LangString> buildingNamePetSize2 => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 14));

	public List<List<string>> buildingIconPetSize1 => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 15));

	public List<LangString> buildingNamePetSize1 => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 16));

	public List<LangString> homeBuffTitle => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 17));

	public List<List<string>> homeBuffIcon => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 18));

	public List<LangString> homeBuffSimpleText => Singleton<TableMgr>.Instance.GetListLangStr("home_labor_type", TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 19));

	public string homeBuffSimpleIcon => TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString homeBuffSimpleIconVStr => TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance().GetVString(rowOffset, 20);

	public static bool operator ==(TDHomeLaborType left, TDHomeLaborType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeLaborType left, TDHomeLaborType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeLaborType? left, TDHomeLaborType? right)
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

	public static bool operator !=(TDHomeLaborType? left, TDHomeLaborType? right)
	{
		return !(left == right);
	}
}
