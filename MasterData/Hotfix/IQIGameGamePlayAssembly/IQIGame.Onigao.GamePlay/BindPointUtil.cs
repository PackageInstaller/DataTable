using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class BindPointUtil
{
	public static Transform GetBindPoint(int pointId, Transform rootPoint)
	{
		return FindBindPoint(pointId, rootPoint);
	}

	public static Transform GetBindPoint(EntityBindPointCommonType type, Transform rootPoint)
	{
		return FindBindPoint((int)type, rootPoint);
	}

	private static Transform FindBindPoint(int pointId, Transform rootPoint)
	{
		if (pointId <= 0)
		{
			return rootPoint;
		}
		CfgEntityBindPoint cfgEntityBindPoint = TableCenter.entityBindPoint.Get(pointId);
		if (cfgEntityBindPoint == null)
		{
			LogGame.LogError($"根据挂点id：{pointId} 找不到对应的配置。");
			return rootPoint;
		}
		Transform transform = rootPoint.Find(cfgEntityBindPoint.Path);
		if (transform == null)
		{
			LogGame.LogError("实体【" + rootPoint.name + "】上找不到挂点：" + cfgEntityBindPoint.Path + "。");
			return rootPoint;
		}
		return transform;
	}

	public static Transform FindBindPointRecursive(string name, Transform root)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name is null.");
		}
		if (root.name == name)
		{
			return root;
		}
		foreach (Transform item in root)
		{
			Transform transform = FindBindPointRecursive(name, item);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
