using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDHomeObject
{
	public int rowOffset;

	public string ObjResourceName
	{
		get
		{
			if (string.IsNullOrEmpty(objResouce))
			{
				return objResouce;
			}
			int num = objResouce.LastIndexOf('/');
			if (num == -1)
			{
				return objResouce;
			}
			if (num == objResouce.Length - 1)
			{
				return string.Empty;
			}
			return objResouce.Substring(num + 1);
		}
	}

	public Vector3 nameHudPos
	{
		get
		{
			if (objNameOffset.Count >= 3)
			{
				return new Vector3(objNameOffset.get_Item(0), objNameOffset.get_Item(1), objNameOffset.get_Item(2));
			}
			return new Vector3(0f, 1.65f, 0f);
		}
	}

	public int id => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString objName => Singleton<TableMgr>.Instance.GetLangStr("home_object", TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 1));

	public string objResouce => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString objResouceVStr => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] objIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> objType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 4));

	public string objDesc => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString objDescVStr => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 5);

	public int objLevel => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetInt(rowOffset, 6);

	public int objRare => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> homeItemSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> objOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> objSize => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> petAreaSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 11));

	public List<float> grassEraseSize => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 12));

	public List<float> objNameOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 13));

	public int locationStyle => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetInt(rowOffset, 14);

	public List<float> skillWorkTarget => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 15));

	public string _desc => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString _descVStr => TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 16);

	public List<float> buildingLens => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 17));

	public List<float> buildingLensMainUI => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetInstance().GetVString(rowOffset, 18));

	public List<float> GetBoxParams()
	{
		return objSize;
	}

	public List<float> GetLensParams()
	{
		return buildingLens;
	}

	public List<float> GetSkillWorkParams()
	{
		return skillWorkTarget;
	}

	public List<float> GetMainUIFocusTransParams()
	{
		return buildingLensMainUI;
	}

	public string GetObjResource()
	{
		return StringTool.Concat(objResouce, ".prefab");
	}

	public static bool operator ==(TDHomeObject left, TDHomeObject right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeObject left, TDHomeObject right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeObject? left, TDHomeObject? right)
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

	public static bool operator !=(TDHomeObject? left, TDHomeObject? right)
	{
		return !(left == right);
	}
}
