using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDWorldAreaExtend
{
	private static readonly Dictionary<int, Vector3> s_AreaPosVecCache = new Dictionary<int, Vector3>();

	private static readonly Dictionary<int, float> s_AABBAreaCache = new Dictionary<int, float>();

	internal static void ClearCache()
	{
		s_AreaPosVecCache.Clear();
		s_AABBAreaCache.Clear();
	}

	public static List<List<float>> VerticesList(this TDWorldArea td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.verticesVStr);
	}

	public static List<Vector3> VerticesListVec(this TDWorldArea td)
	{
		return Singleton<TableMgr>.Instance.GetWorldPathNodeListVector3(td.verticesVStr);
	}

	public static float AABBArea(this TDWorldArea td)
	{
		int rowOffset = td.rowOffset;
		if (!s_AABBAreaCache.TryGetValue(rowOffset, out var value))
		{
			value = CalculateAABBArea(td.VerticesListVec());
			s_AABBAreaCache.set_Item(rowOffset, value);
		}
		return value;
	}

	public static Vector3 AreaPosVec(this TDWorldArea td)
	{
		int rowOffset = td.rowOffset;
		if (!s_AreaPosVecCache.TryGetValue(rowOffset, out var value))
		{
			value = ToVector3(td.areaPos);
			s_AreaPosVecCache.set_Item(rowOffset, value);
		}
		return value;
	}

	public static bool IsInArea(this TDWorldArea td, Vector3 pos, bool needHeightCheck)
	{
		Vector3 center = td.AreaPosVec();
		if (needHeightCheck)
		{
			float areaHeight = TDWorldAreaTable.GetAreaHeight(in td);
			if (pos.y < center.y || pos.y > center.y + areaHeight)
			{
				return false;
			}
		}
		List<Vector3> areaVertices = td.VerticesListVec();
		return IsInArea(pos, areaVertices, center);
	}

	public static bool IsInArea(Vector3 position, IReadOnlyList<Vector3> areaVertices, Vector3 center)
	{
		int count = areaVertices.Count;
		if (count <= 2)
		{
			return false;
		}
		int num = 0;
		Vector3 linePoint = center + areaVertices.get_Item(count - 1);
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = center + areaVertices.get_Item(i);
			if (HitLine(position, linePoint, vector))
			{
				num++;
			}
			linePoint = vector;
		}
		return num % 2 == 1;
	}

	private static bool HitLine(Vector3 rayPoint, Vector3 linePoint0, Vector3 linePoint1)
	{
		if (linePoint0.z == linePoint1.z)
		{
			return false;
		}
		float num = (rayPoint.z - linePoint0.z) / (linePoint1.z - linePoint0.z);
		if (num <= 0f || num > 1f)
		{
			return false;
		}
		return Mathf.Lerp(linePoint0.x, linePoint1.x, num) >= rayPoint.x;
	}

	public static bool IsInArea_Convex(Vector3 position, IReadOnlyList<IReadOnlyList<float>> areaVertices)
	{
		int count = areaVertices.Count;
		if (count <= 2)
		{
			return false;
		}
		float num = 0f;
		Vector3 vector = ToVector3(areaVertices.get_Item(count - 1));
		for (int i = 0; i < count; i++)
		{
			Vector3 vector2 = ToVector3(areaVertices.get_Item(i));
			Vector3 lhs = vector2 - vector;
			lhs.y = 0f;
			float num2 = Mathf.Sign(Vector3.Cross(rhs: position - vector, lhs: lhs).y);
			vector = vector2;
			if (num == 0f)
			{
				num = num2;
			}
			else if (num2 != 0f && num != num2)
			{
				return false;
			}
		}
		return true;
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

	public static float CalculateAABBArea(IReadOnlyList<IReadOnlyList<float>> areaVertices)
	{
		int count = areaVertices.Count;
		if (count <= 2)
		{
			return 0f;
		}
		Vector3 vector = ToVector3(areaVertices.get_Item(0));
		Vector3 vector2 = vector;
		for (int i = 1; i < count; i++)
		{
			Vector3 vector3 = ToVector3(areaVertices.get_Item(i));
			vector.x = Mathf.Min(vector.x, vector3.x);
			vector.z = Mathf.Min(vector.z, vector3.z);
			vector2.x = Mathf.Max(vector2.x, vector3.x);
			vector2.z = Mathf.Max(vector2.z, vector3.z);
		}
		return (vector2.z - vector.z) * (vector2.x - vector.x);
	}

	public static float CalculateAABBArea(IReadOnlyList<Vector3> areaVertices)
	{
		int count = areaVertices.Count;
		if (count <= 2)
		{
			return 0f;
		}
		Vector3 vector = areaVertices.get_Item(0);
		Vector3 vector2 = vector;
		for (int i = 1; i < count; i++)
		{
			Vector3 vector3 = areaVertices.get_Item(i);
			vector.x = Mathf.Min(vector.x, vector3.x);
			vector.z = Mathf.Min(vector.z, vector3.z);
			vector2.x = Mathf.Max(vector2.x, vector3.x);
			vector2.z = Mathf.Max(vector2.z, vector3.z);
		}
		return (vector2.z - vector.z) * (vector2.x - vector.x);
	}
}
