using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldEmp
{
	public int rowOffset;

	public List<EmpTempData> GetEmpTempList
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(actionTempListVStr, out var obj))
			{
				obj = ParseEmpTempList();
				Singleton<TableMgr>.Instance.SetObj(actionTempListVStr, obj);
			}
			return obj as List<EmpTempData>;
		}
	}

	public int id => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetInt(rowOffset, 1);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetVString(rowOffset, 3));

	public int probability => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetInt(rowOffset, 4);

	public int cdTime => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetInt(rowOffset, 5);

	public string actionTempList => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString actionTempListVStr => TDBaseTable<TDWorldEmpTable, TDWorldEmp, int>.GetInstance().GetVString(rowOffset, 6);

	public Vector3 GetPos()
	{
		return position.ToVec3();
	}

	public Vector3 GetRot()
	{
		return rotation.ToVec3();
	}

	private List<EmpTempData> ParseEmpTempList()
	{
		if (string.IsNullOrEmpty(actionTempList))
		{
			return null;
		}
		List<List<string>> retList = AzurCollectionPool<List<List<string>>, List<string>>.Get();
		actionTempList.ToListList(ref retList);
		if (retList.Count == 0)
		{
			retList.Clear();
			AzurCollectionPool<List<List<string>>, List<string>>.Release(retList);
			return null;
		}
		List<EmpTempData> list = new List<EmpTempData>();
		for (int i = 0; i < retList.Count; i++)
		{
			if (retList.get_Item(i).Count >= 2 && int.TryParse(retList.get_Item(i).get_Item(0), out var result) && !string.IsNullOrEmpty(retList.get_Item(i).get_Item(1)))
			{
				list.Add(new EmpTempData
				{
					weight = result,
					empTemplatePath = retList.get_Item(i).get_Item(1)
				});
			}
		}
		return list;
	}

	public static bool operator ==(TDWorldEmp left, TDWorldEmp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEmp left, TDWorldEmp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEmp? left, TDWorldEmp? right)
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

	public static bool operator !=(TDWorldEmp? left, TDWorldEmp? right)
	{
		return !(left == right);
	}
}
