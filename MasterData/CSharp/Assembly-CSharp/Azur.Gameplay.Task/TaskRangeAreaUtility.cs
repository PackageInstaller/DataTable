using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public static class TaskRangeAreaUtility
{
	public static bool TryAddAreaCheck(int shapeType, int areaId, Vector3Data position, Vector3Data scale, out uint areaUid, Action<IAreaUint, bool> onAreaIn, Action<IAreaUint, bool> onAreaOut)
	{
		areaUid = 0u;
		if (shapeType == 0)
		{
			if (areaId > 0)
			{
				return AzurWorld.areaManager.AddAreaCheck(areaId, out areaUid, onAreaIn, onAreaOut);
			}
			return false;
		}
		Vector3 center = position?.ToVector3() ?? Vector3.zero;
		Vector3 vector = scale?.ToVector3() ?? Vector3.one;
		CustomShapeArg customArg = new CustomShapeArg
		{
			center = center,
			vertices = new List<Vector3>()
		};
		switch (shapeType)
		{
		case 1:
			customArg.shapeType = WorldAreaUnitTypeDefine.Circle;
			customArg.height = 0f;
			customArg.vertices.Add(new Vector3(Mathf.Abs(vector.x), 0f, 0f));
			break;
		case 2:
			SetHeightShapeCenter(ref customArg, center, Mathf.Abs(vector.y));
			customArg.shapeType = WorldAreaUnitTypeDefine.Rect;
			customArg.vertices.Add(new Vector3(Mathf.Abs(vector.x), 0f, Mathf.Abs(vector.z)));
			break;
		case 3:
			SetHeightShapeCenter(ref customArg, center, Mathf.Abs(vector.y));
			customArg.shapeType = WorldAreaUnitTypeDefine.Cylinder;
			customArg.vertices.Add(new Vector3(Mathf.Abs(vector.x), 0f, 0f));
			break;
		default:
			return false;
		}
		return AzurWorld.areaManager.AddCustomAreaCheck(customArg, out areaUid, onAreaIn, onAreaOut);
	}

	private static void SetHeightShapeCenter(ref CustomShapeArg customArg, Vector3 center, float height)
	{
		customArg.center = center - Vector3.up * (height * 0.5f);
		customArg.height = height;
	}

	public static bool IsControllingHeroUnit(IAreaUint unit)
	{
		if (!(unit is HeroEntity heroEntity))
		{
			return false;
		}
		HeroEntity heroEntity2 = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2?.data == null || heroEntity.data == null)
		{
			return false;
		}
		return heroEntity2.data.entityId == heroEntity.data.entityId;
	}
}
