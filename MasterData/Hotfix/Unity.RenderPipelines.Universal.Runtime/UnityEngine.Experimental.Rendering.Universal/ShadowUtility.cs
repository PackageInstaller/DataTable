using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Experimental.Rendering.Universal.LibTessDotNet;

namespace UnityEngine.Experimental.Rendering.Universal;

internal class ShadowUtility
{
	internal struct Edge : IComparable<Edge>
	{
		public int vertexIndex0;

		public int vertexIndex1;

		public Vector4 tangent;

		private bool compareReversed;

		public void AssignVertexIndices(int vi0, int vi1)
		{
			vertexIndex0 = vi0;
			vertexIndex1 = vi1;
			compareReversed = vi0 > vi1;
		}

		public int Compare(Edge a, Edge b)
		{
			int num = (a.compareReversed ? a.vertexIndex1 : a.vertexIndex0);
			int num2 = (a.compareReversed ? a.vertexIndex0 : a.vertexIndex1);
			int num3 = (b.compareReversed ? b.vertexIndex1 : b.vertexIndex0);
			int num4 = (b.compareReversed ? b.vertexIndex0 : b.vertexIndex1);
			int num5 = num - num3;
			int result = num2 - num4;
			if (num5 == 0)
			{
				return result;
			}
			return num5;
		}

		public int CompareTo(Edge edgeToCompare)
		{
			return Compare(this, edgeToCompare);
		}
	}

	private static Edge CreateEdge(int triangleIndexA, int triangleIndexB, List<Vector3> vertices, List<int> triangles)
	{
		Edge result = default;
		result.AssignVertexIndices(triangles.get_Item(triangleIndexA), triangles.get_Item(triangleIndexB));
		Vector3 vector = vertices.get_Item(result.vertexIndex0);
		Vector3 rhs = Vector3.Normalize(vertices.get_Item(result.vertexIndex1) - vector);
		result.tangent = Vector3.Cross(-Vector3.forward, rhs);
		return result;
	}

	private static void PopulateEdgeArray(List<Vector3> vertices, List<int> triangles, List<Edge> edges)
	{
		for (int i = 0; i < triangles.Count; i += 3)
		{
			edges.Add(CreateEdge(i, i + 1, vertices, triangles));
			edges.Add(CreateEdge(i + 1, i + 2, vertices, triangles));
			edges.Add(CreateEdge(i + 2, i, vertices, triangles));
		}
	}

	private static bool IsOutsideEdge(int edgeIndex, List<Edge> edgesToProcess)
	{
		int num = edgeIndex - 1;
		int num2 = edgeIndex + 1;
		int count = edgesToProcess.Count;
		Edge edge = edgesToProcess.get_Item(edgeIndex);
		if (num < 0 || edge.CompareTo(edgesToProcess.get_Item(edgeIndex - 1)) != 0)
		{
			if (num2 < count)
			{
				return edge.CompareTo(edgesToProcess.get_Item(edgeIndex + 1)) != 0;
			}
			return true;
		}
		return false;
	}

	private static void SortEdges(List<Edge> edgesToProcess)
	{
		edgesToProcess.Sort();
	}

	private static void CreateShadowTriangles(List<Vector3> vertices, List<int> triangles, List<Vector4> tangents, List<Edge> edges)
	{
		for (int i = 0; i < edges.Count; i++)
		{
			if (IsOutsideEdge(i, edges))
			{
				Edge edge = edges.get_Item(i);
				tangents.set_Item(edge.vertexIndex1, -edge.tangent);
				int count = vertices.Count;
				vertices.Add(vertices.get_Item(edge.vertexIndex0));
				tangents.Add(-edge.tangent);
				triangles.Add(edge.vertexIndex0);
				triangles.Add(count);
				triangles.Add(edge.vertexIndex1);
			}
		}
	}

	private static object InterpCustomVertexData(Vec3 position, object[] data, float[] weights)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	private static void InitializeTangents(int tangentsToAdd, List<Vector4> tangents)
	{
		for (int i = 0; i < tangentsToAdd; i++)
		{
			tangents.Add(Vector4.zero);
		}
	}

	public static void GenerateShadowMesh(Mesh mesh, Vector3[] shapePath)
	{
		Color color = new Color(0f, 0f, 0f, 1f);
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		List<Vector4> list3 = new List<Vector4>();
		int num = shapePath.Length;
		ContourVertex[] array = new ContourVertex[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new ContourVertex
			{
				Position = new Vec3
				{
					X = shapePath[i].x,
					Y = shapePath[i].y
				},
				Data = color
			};
		}
		Tess tess = new Tess();
		tess.AddContour(array, ContourOrientation.Original);
		tess.Tessellate(WindingRule.EvenOdd, ElementType.Polygons, 3, InterpCustomVertexData);
		int[] collection = ((IEnumerable<int>)tess.Elements).Select((Func<int, int>)((int num2) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		})).ToArray();
		Vector3[] collection2 = ((IEnumerable<ContourVertex>)tess.Vertices).Select((Func<ContourVertex, Vector3>)((ContourVertex v) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < -1)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xFC*/;
		})).ToArray();
		list.AddRange(collection2);
		list2.AddRange(collection);
		InitializeTangents(list.Count, list3);
		List<Edge> list4 = new List<Edge>();
		PopulateEdgeArray(list, list2, list4);
		SortEdges(list4);
		CreateShadowTriangles(list, list2, list3, list4);
		Vector3[] vertices = list.ToArray();
		int[] triangles = list2.ToArray();
		Vector4[] tangents = list3.ToArray();
		mesh.Clear();
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.tangents = tangents;
	}

	public ShadowUtility()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
