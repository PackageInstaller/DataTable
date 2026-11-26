using Azur.Gameplay.Table;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AreaCheckCustomShape : AreaCheckWorldAreaUnitCfg
{
	public void InitCustom(CustomShapeArg customArg)
	{
		worldAreaUnitCfgId = 0;
		areaType = customArg.shapeType;
		areaPos = customArg.center;
		height = customArg.height;
		vecList = customArg.vertices;
	}

	public override bool UpdateCheckIn_thread(Vector3 checkPos)
	{
		return TDWorldAreaUnitDefineExtend.IsInArea(checkPos, areaPos, height, vecList, areaType);
	}

	public override bool IsAreaUnitCanCheck_thread(uint uid)
	{
		return true;
	}

	public override bool GetAreaUnitActionCfgId(out int cfgId)
	{
		cfgId = 0;
		return false;
	}

	public override string GetUnitHierachyName()
	{
		return $"CustomShape_{areaType}_center:{areaPos}";
	}

	public override GBox GetBoundsGBox()
	{
		float y = ((height > 0f) ? areaPos.y : float.MinValue);
		float y2 = ((height > 0f) ? (areaPos.y + height) : float.MaxValue);
		switch (areaType)
		{
		case WorldAreaUnitTypeDefine.Rect:
			if (vecList != null && vecList.Count > 0)
			{
				float x = vecList.get_Item(0).x;
				float z = vecList.get_Item(0).z;
				float num = x * 0.5f;
				float num2 = z * 0.5f;
				return GBox.Minmax(new float3(areaPos.x - num, y, areaPos.z - num2), new float3(areaPos.x + num, y2, areaPos.z + num2));
			}
			break;
		case WorldAreaUnitTypeDefine.Circle:
			if (vecList != null && vecList.Count > 0)
			{
				float x3 = vecList.get_Item(0).x;
				return GBox.Minmax(new float3(areaPos.x - x3, float.MinValue, areaPos.z - x3), new float3(areaPos.x + x3, float.MaxValue, areaPos.z + x3));
			}
			break;
		case WorldAreaUnitTypeDefine.Cylinder:
			if (vecList != null && vecList.Count > 0)
			{
				float x2 = vecList.get_Item(0).x;
				return GBox.Minmax(new float3(areaPos.x - x2, y, areaPos.z - x2), new float3(areaPos.x + x2, y2, areaPos.z + x2));
			}
			break;
		case WorldAreaUnitTypeDefine.Polygon_SameHeight:
			if (vecList != null && vecList.Count > 0)
			{
				float3 min = new float3(float.MaxValue, y, float.MaxValue);
				float3 max = new float3(float.MinValue, y2, float.MinValue);
				for (int i = 0; i < vecList.Count; i++)
				{
					Vector3 vector = areaPos + vecList.get_Item(i);
					min.x = math.min(min.x, vector.x);
					min.z = math.min(min.z, vector.z);
					max.x = math.max(max.x, vector.x);
					max.z = math.max(max.z, vector.z);
				}
				return GBox.Minmax(min, max);
			}
			break;
		}
		return new GBox(0, 0);
	}
}
