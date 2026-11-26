using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDWorldAreaUnitDefineExtend
{
	public static int GetSceneId(this TDWorldAreaUnitDefine td)
	{
		int sceneId = td.sceneId;
		if (sceneId.Equals(0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				sceneId = data.sceneId;
			}
		}
		return sceneId;
	}

	public static List<string> GetGamePlayTagCondt(this TDWorldAreaUnitDefine td)
	{
		List<string> gamePlayTagCondt = td.gamePlayTagCondt;
		if ((gamePlayTagCondt == null || gamePlayTagCondt.Count <= 0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				gamePlayTagCondt = data.gamePlayTagCondt;
			}
		}
		return gamePlayTagCondt;
	}

	public static int GetAutoCreate(this TDWorldAreaUnitDefine td)
	{
		int autoCreate = td.autoCreate;
		if (autoCreate.Equals(0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				autoCreate = data.autoCreate;
			}
		}
		return autoCreate;
	}

	public static int GetTriggerActionId(this TDWorldAreaUnitDefine td)
	{
		int triggerActionId = td.triggerActionId;
		if (triggerActionId.Equals(0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				triggerActionId = data.triggerActionId;
			}
		}
		return triggerActionId;
	}

	public static int GetAreaType(this TDWorldAreaUnitDefine td)
	{
		int type = td.type;
		if (type.Equals(0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				type = data.type;
			}
		}
		return type;
	}

	public static float GetHeight(this TDWorldAreaUnitDefine td)
	{
		float height = td.height;
		if (height.Equals(0f) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				height = data.height;
			}
		}
		return height;
	}

	public static List<float> GetAreaPos(this TDWorldAreaUnitDefine td)
	{
		List<float> areaPos = td.areaPos;
		if ((areaPos == null || areaPos.Count <= 0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				areaPos = data.areaPos;
			}
		}
		return areaPos;
	}

	public static int GetCheckPriority(this TDWorldAreaUnitDefine td)
	{
		int checkPriority = td.checkPriority;
		if (checkPriority.Equals(0) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				checkPriority = data.checkPriority;
			}
		}
		if (checkPriority != 0)
		{
			return checkPriority;
		}
		return 3;
	}

	public static List<Vector3> VerticesListVec(this TDWorldAreaUnitDefine td)
	{
		string vertices = td.vertices;
		if (string.IsNullOrEmpty(vertices) && td.useTemplateId != 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(td.useTemplateId);
			if (data != null)
			{
				vertices = data.vertices;
			}
		}
		return Singleton<TableMgr>.Instance.GetWorldPathNodeListVector3(vertices.ToVString());
	}

	public static float CalculateRange(this TDWorldAreaUnitDefine td)
	{
		List<Vector3> list = td.VerticesListVec();
		int count = list.Count;
		int num = 50;
		WorldAreaUnitTypeDefine areaType = (WorldAreaUnitTypeDefine)td.GetAreaType();
		if (count > 0)
		{
			switch (areaType)
			{
			case WorldAreaUnitTypeDefine.Circle:
				return list.get_Item(0).x + (float)num;
			case WorldAreaUnitTypeDefine.Cylinder:
				return list.get_Item(0).x + (float)num;
			case WorldAreaUnitTypeDefine.Rect:
			{
				Vector3 vector4 = list.get_Item(0);
				return math.max(vector4.x, vector4.z) / 2f + (float)num;
			}
			case WorldAreaUnitTypeDefine.Polygon_SameHeight:
			{
				Vector3 vector = list.get_Item(0);
				Vector3 vector2 = vector;
				for (int i = 1; i < count; i++)
				{
					Vector3 vector3 = list.get_Item(i);
					vector.x = Mathf.Min(vector.x, vector3.x);
					vector.z = Mathf.Min(vector.z, vector3.z);
					vector2.x = Mathf.Max(vector2.x, vector3.x);
					vector2.z = Mathf.Max(vector2.z, vector3.z);
				}
				return math.max(vector2.z - vector.z, vector2.x - vector.x) * 0.71f + (float)num;
			}
			}
		}
		return 1f;
	}

	public static bool IsInArea(Vector3 pos, Vector3 center, float height, List<Vector3> vecList, WorldAreaUnitTypeDefine areaType)
	{
		if (WorldAreaUnitTypeDefine.Circle != areaType && height > 0f && (pos.y < center.y || pos.y > center.y + height))
		{
			return false;
		}
		switch (areaType)
		{
		case WorldAreaUnitTypeDefine.Circle:
		{
			if (vecList.Count < 1)
			{
				return false;
			}
			float x2 = vecList.get_Item(0).x;
			return (center - pos).sqrMagnitude < x2 * x2;
		}
		case WorldAreaUnitTypeDefine.Cylinder:
		{
			if (vecList.Count < 1)
			{
				return false;
			}
			float x3 = vecList.get_Item(0).x;
			float num3 = center.x - pos.x;
			float num4 = center.z - pos.z;
			return num3 * num3 + num4 * num4 < x3 * x3;
		}
		case WorldAreaUnitTypeDefine.Rect:
		{
			if (vecList.Count < 1)
			{
				return false;
			}
			float x = vecList.get_Item(0).x;
			float z = vecList.get_Item(0).z;
			float num = x / 2f;
			if (pos.x < center.x - num || pos.x > center.x + num)
			{
				return false;
			}
			float num2 = z / 2f;
			if (pos.z >= center.z - num2)
			{
				return pos.z <= center.z + num2;
			}
			return false;
		}
		case WorldAreaUnitTypeDefine.Polygon_SameHeight:
			return TDWorldAreaExtend.IsInArea(pos, vecList, center);
		default:
			return false;
		}
	}

	public static Vector3 ToVector3(IReadOnlyList<float> list)
	{
		float x = 0f;
		float y = 0f;
		float z = 0f;
		int count = list.Count;
		if (count > 0)
		{
			x = list.get_Item(0);
			if (count > 1)
			{
				y = list.get_Item(1);
				if (count > 2)
				{
					z = list.get_Item(2);
				}
			}
		}
		return new Vector3(x, y, z);
	}
}
