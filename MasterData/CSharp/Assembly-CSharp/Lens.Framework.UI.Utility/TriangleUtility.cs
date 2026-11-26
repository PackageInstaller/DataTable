using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Lens.Framework.UI.Utility;

public static class TriangleUtility
{
	private struct CutInfo
	{
		public Vector2 cutDirection;

		public Vector2 point;

		public VertexHelper vertexHelper;

		public Dictionary<int, int> cutDict;
	}

	public static void CutTriangles(VertexHelper vh, in Vector2 cutDirection, in Vector2 point)
	{
		CutInfo info = new CutInfo
		{
			cutDirection = cutDirection,
			point = point,
			vertexHelper = vh,
			cutDict = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get()
		};
		int currentIndexCount = vh.currentIndexCount;
		for (int i = 0; i < currentIndexCount; i += 3)
		{
			CutTriangleInternal(in info, i);
		}
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(info.cutDict);
	}

	private static void CutTriangleInternal(in CutInfo info, int id)
	{
		VertexHelper vertexHelper = info.vertexHelper;
		int vertexIndex = vertexHelper.GetVertexIndex(id);
		int vertexIndex2 = vertexHelper.GetVertexIndex(id + 1);
		int vertexIndex3 = vertexHelper.GetVertexIndex(id + 2);
		UIVertex vertex = default;
		UIVertex vertex2 = default;
		UIVertex vertex3 = default;
		vertexHelper.PopulateUIVertex(ref vertex, vertexIndex);
		vertexHelper.PopulateUIVertex(ref vertex2, vertexIndex2);
		vertexHelper.PopulateUIVertex(ref vertex3, vertexIndex3);
		int num = OnLine(in vertex, in vertex2, vertexIndex, vertexIndex2, in info);
		int num2 = OnLine(in vertex2, in vertex3, vertexIndex2, vertexIndex3, in info);
		int num3 = OnLine(in vertex3, in vertex, vertexIndex3, vertexIndex, in info);
		if (num >= 0)
		{
			if (num2 >= 0)
			{
				vertexHelper.SetVertexIndex(id + 1, num);
				vertexHelper.AddTriangle(num, num2, vertexIndex3);
				vertexHelper.AddTriangle(num, vertexIndex2, num2);
			}
			else if (num3 >= 0)
			{
				vertexHelper.SetVertexIndex(id, num3);
				vertexHelper.AddTriangle(num3, num, vertexIndex2);
				vertexHelper.AddTriangle(num3, vertexIndex, num);
			}
		}
		else if (num2 >= 0 && num3 >= 0)
		{
			vertexHelper.SetVertexIndex(id + 2, num2);
			vertexHelper.AddTriangle(num2, num3, vertexIndex);
			vertexHelper.AddTriangle(num2, vertexIndex3, num3);
		}
	}

	private static int OnLine(in UIVertex v1, in UIVertex v2, int id1, int id2, in CutInfo info)
	{
		int key = ((id1 < id2) ? ((id1 << 16) | id2) : ((id2 << 16) | id1));
		if (info.cutDict.TryGetValue(key, out var value))
		{
			return value;
		}
		Vector2 cutDirection = info.cutDirection;
		Vector3 position = v1.position;
		Vector3 position2 = v2.position;
		float num = (position2.x - position.x) * cutDirection.y - (position2.y - position.y) * cutDirection.x;
		if (num == 0f)
		{
			return -1;
		}
		Vector2 point = info.point;
		float num2 = ((point.x - position.x) * cutDirection.y - (point.y - position.y) * cutDirection.x) / num;
		if (num2 > 1f || num2 <= 0f)
		{
			return -1;
		}
		UIVertexLerp(in v1, in v2, num2, out var vert);
		info.vertexHelper.AddVert(vert);
		value = info.vertexHelper.currentVertCount - 1;
		info.cutDict.Add(key, value);
		return value;
	}

	public static void UIVertexLerp(in UIVertex v1, in UIVertex v2, float f, out UIVertex vert)
	{
		vert = new UIVertex
		{
			position = Vector3.Lerp(v1.position, v2.position, f),
			normal = Vector3.Lerp(v1.normal, v2.normal, f),
			tangent = Vector4.Lerp(v1.tangent, v2.tangent, f),
			color = Color32.Lerp(v1.color, v2.color, f),
			uv0 = Vector4.Lerp(v1.uv0, v2.uv0, f),
			uv1 = Vector4.Lerp(v1.uv1, v2.uv1, f),
			uv2 = Vector4.Lerp(v1.uv2, v2.uv2, f),
			uv3 = Vector4.Lerp(v1.uv3, v2.uv3, f)
		};
	}
}
