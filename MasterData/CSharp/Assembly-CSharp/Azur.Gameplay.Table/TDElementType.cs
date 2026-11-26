using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDElementType
{
	public int rowOffset;

	public int id => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("element_type", TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString abbrName => Singleton<TableMgr>.Instance.GetLangStr("element_type", TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 2));

	public string elementColor => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString elementColorVStr => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] petPuzzleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 4));

	public List<string> petPuzzleColor => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] petElem => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] professionColor => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] elementIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] teamElementIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 9));

	public string professionRectangleColor => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString professionRectangleColorVStr => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 10);

	public string[] skillElem => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 11));

	public List<List<int>> restraint => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<int>> kiboRestraint => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 13));

	public string dungeonElementColor => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString dungeonElementColorVStr => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 14);

	public string[] dungeonElementIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 15));

	public string[] kiboCardIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 16));

	public string[] kiboCardEleBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 17));

	public string[] kiboBoxCardEleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] kiboDuelCard => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 19));

	public string kiboDuelNameColor => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString kiboDuelNameColorVStr => TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 20);

	public string[] admissioneffects => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 21));

	public string[] elementalaltarEffect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 22));

	public string[] elementiconography => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 23));

	public string[] elementPetBox => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance().GetVString(rowOffset, 24));

	public List<List<int>> GetRestraint(bool isKiboDuel = false)
	{
		if (!isKiboDuel)
		{
			return restraint;
		}
		return kiboRestraint;
	}

	public static bool operator ==(TDElementType left, TDElementType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDElementType left, TDElementType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDElementType? left, TDElementType? right)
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

	public static bool operator !=(TDElementType? left, TDElementType? right)
	{
		return !(left == right);
	}
}
