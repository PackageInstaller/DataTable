using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDHomeDormFurnitureCamera
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetInt(rowOffset, 0);

	public string doubleInteractIdleAnimateName => TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString doubleInteractIdleAnimateNameVStr => TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 1);

	public string doubleFurnitureMontageName => TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString doubleFurnitureMontageNameVStr => TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 2);

	public List<float> pose => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> interactPoint => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>.GetInstance().GetVString(rowOffset, 4));

	public void GetFurnitureCameraLocalPosAndRot(out Vector3 localPos, out Vector3 localRot)
	{
		if (pose.Count != 6)
		{
			localPos = Vector3.zero;
			localRot = Vector3.zero;
		}
		else
		{
			localPos = new Vector3(pose.get_Item(0), pose.get_Item(1), pose.get_Item(2));
			localRot = new Vector3(pose.get_Item(3), pose.get_Item(4), pose.get_Item(5));
		}
	}

	public List<int> GetFurnitureCameraRelatedInteractPointConfigIdList()
	{
		return interactPoint;
	}

	public static bool operator ==(TDHomeDormFurnitureCamera left, TDHomeDormFurnitureCamera right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormFurnitureCamera left, TDHomeDormFurnitureCamera right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormFurnitureCamera? left, TDHomeDormFurnitureCamera? right)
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

	public static bool operator !=(TDHomeDormFurnitureCamera? left, TDHomeDormFurnitureCamera? right)
	{
		return !(left == right);
	}
}
