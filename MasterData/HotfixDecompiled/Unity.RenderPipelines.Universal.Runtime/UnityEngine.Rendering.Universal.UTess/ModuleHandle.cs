namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct ModuleHandle
	{
		internal static readonly int kMaxArea = 65536;

		internal static readonly int kMaxEdgeCount = 65536;

		internal static readonly int kMaxIndexCount = 65536;

		internal static readonly int kMaxVertexCount = 65536;

		internal static readonly int kMaxTriangleCount = kMaxIndexCount / 3;

		internal static readonly int kMaxRefineIterations = 48;

		internal static readonly int kMaxSmoothenIterations = 256;

		internal static readonly float kIncrementAreaFactor = 1.2f;

		internal static void Copy<T>(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) where T : struct
		{
			NativeArray<T>.Copy(src, srcIndex, dst, dstIndex, length);
		}

		internal static void Copy<T>(NativeArray<T> src, NativeArray<T> dst, int length) where T : struct
		{
			Copy(src, 0, dst, 0, length);
		}

		internal unsafe static void InsertionSort<T, U>(void* array, int lo, int hi, U comp) where T : struct where U : IComparer<T>
		{
			for (int i = lo; i < hi; i++)
			{
				int num = i;
				T val = UnsafeUtility.ReadArrayElement<T>(array, i + 1);
				while (num >= lo && comp.Compare(val, UnsafeUtility.ReadArrayElement<T>(array, num)) < 0)
				{
					UnsafeUtility.WriteArrayElement(array, num + 1, UnsafeUtility.ReadArrayElement<T>(array, num));
					num--;
				}
				UnsafeUtility.WriteArrayElement(array, num + 1, val);
			}
		}

		internal static int GetLower<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			int num = 0;
			int num2 = count - 1;
			int result = num - 1;
			while (num <= num2)
			{
				int num3 = num + num2 >> 1;
				float t = 0f;
				if (condition.Test(values[num3], check, ref t))
				{
					result = num3;
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			return result;
		}

		internal static int GetUpper<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			int num = 0;
			int num2 = count - 1;
			int result = num2 + 1;
			while (num <= num2)
			{
				int num3 = num + num2 >> 1;
				float t = 0f;
				if (condition.Test(values[num3], check, ref t))
				{
					result = num3;
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return result;
		}

		internal static int GetEqual<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			int num = 0;
			int num2 = count - 1;
			while (num <= num2)
			{
				int num3 = num + num2 >> 1;
				float t = 0f;
				condition.Test(values[num3], check, ref t);
				if (t == 0f)
				{
					return num3;
				}
				if (t <= 0f)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			return -1;
		}

		internal static float OrientFast(float2 a, float2 b, float2 c)
		{
			if (WrappersManagerImpl.IsPatched(496))
			{
				return WrappersManagerImpl.GetPatch(496).__Gen_Wrap_200(a, b, c);
			}
			float num = 1.110223E-16f;
			float num2 = (b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y);
			if (math.abs(num2) < num)
			{
				return 0f;
			}
			return num2;
		}

		internal static double OrientFastDouble(double2 a, double2 b, double2 c)
		{
			if (WrappersManagerImpl.IsPatched(482))
			{
				return WrappersManagerImpl.GetPatch(482).__Gen_Wrap_187(a, b, c);
			}
			double num = 1.1102230246251565E-16;
			double num2 = (b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y);
			if (math.abs(num2) < num)
			{
				return 0.0;
			}
			return num2;
		}

		internal static UCircle CircumCircle(UTriangle tri)
		{
			if (WrappersManagerImpl.IsPatched(2975))
			{
				return WrappersManagerImpl.GetPatch(2975).__Gen_Wrap_933(tri);
			}
			float num = tri.va.x * tri.va.x;
			float num2 = tri.vb.x * tri.vb.x;
			float num3 = tri.vc.x * tri.vc.x;
			float num4 = tri.va.y * tri.va.y;
			float num5 = tri.vb.y * tri.vb.y;
			float num6 = tri.vc.y * tri.vc.y;
			float num7 = 2f * ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vb.y - tri.va.y) * (tri.vc.x - tri.va.x));
			float num8 = ((tri.vc.y - tri.va.y) * (num2 - num + num5 - num4) + (tri.va.y - tri.vb.y) * (num3 - num + num6 - num4)) / num7;
			float num9 = ((tri.va.x - tri.vc.x) * (num2 - num + num5 - num4) + (tri.vb.x - tri.va.x) * (num3 - num + num6 - num4)) / num7;
			float num10 = tri.va.x - num8;
			float num11 = tri.va.y - num9;
			return new UCircle
			{
				center = new float2(num8, num9),
				radius = math.sqrt(num10 * num10 + num11 * num11)
			};
		}

		[IDTag(1)]
		internal static bool IsInsideCircle(UCircle c, float2 v)
		{
			if (WrappersManagerImpl.IsPatched(2999))
			{
				return WrappersManagerImpl.GetPatch(2999).__Gen_Wrap_958(c, v);
			}
			return math.distance(v, c.center) < c.radius;
		}

		internal static float TriangleArea(float2 va, float2 vb, float2 vc)
		{
			if (WrappersManagerImpl.IsPatched(2976))
			{
				return WrappersManagerImpl.GetPatch(2976).__Gen_Wrap_200(va, vb, vc);
			}
			float3 float5 = new float3(va.x, va.y, 0f);
			float3 float6 = new float3(vb.x, vb.y, 0f);
			return math.abs(math.cross(y: float5 - new float3(vc.x, vc.y, 0f), x: float5 - float6).z) * 0.5f;
		}

		internal static float Sign(float2 p1, float2 p2, float2 p3)
		{
			if (WrappersManagerImpl.IsPatched(3000))
			{
				return WrappersManagerImpl.GetPatch(3000).__Gen_Wrap_200(p1, p2, p3);
			}
			return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
		}

		internal static bool IsInsideTriangle(float2 pt, float2 v1, float2 v2, float2 v3)
		{
			if (WrappersManagerImpl.IsPatched(3001))
			{
				return WrappersManagerImpl.GetPatch(3001).__Gen_Wrap_210(pt, v1, v2, v3);
			}
			float num = Sign(pt, v1, v2);
			float num2 = Sign(pt, v2, v3);
			float num3 = Sign(pt, v3, v1);
			bool flag = num < 0f || num2 < 0f || num3 < 0f;
			bool flag2 = num > 0f || num2 > 0f || num3 > 0f;
			return !(flag & flag2);
		}

		internal static bool IsInsideTriangleApproximate(float2 pt, float2 v1, float2 v2, float2 v3)
		{
			if (WrappersManagerImpl.IsPatched(3002))
			{
				return WrappersManagerImpl.GetPatch(3002).__Gen_Wrap_210(pt, v1, v2, v3);
			}
			float num = TriangleArea(v1, v2, v3);
			float num2 = TriangleArea(pt, v1, v2);
			float num3 = TriangleArea(pt, v2, v3);
			float num4 = TriangleArea(pt, v3, v1);
			float num5 = 1.110223E-16f;
			return Mathf.Abs(num - (num2 + num3 + num4)) < num5;
		}

		[IDTag(0)]
		internal static bool IsInsideCircle(float2 a, float2 b, float2 c, float2 p)
		{
			if (WrappersManagerImpl.IsPatched(506))
			{
				return WrappersManagerImpl.GetPatch(506).__Gen_Wrap_210(a, b, c, p);
			}
			float num = math.dot(a, a);
			float num2 = math.dot(b, b);
			float num3 = math.dot(c, c);
			float x = a.x;
			float y = a.y;
			float x2 = b.x;
			float y2 = b.y;
			float x3 = c.x;
			float y3 = c.y;
			float num4 = (num * (y3 - y2) + num2 * (y - y3) + num3 * (y2 - y)) / (x * (y3 - y2) + x2 * (y - y3) + x3 * (y2 - y));
			float num5 = (num * (x3 - x2) + num2 * (x - x3) + num3 * (x2 - x)) / (y * (x3 - x2) + y2 * (x - x3) + y3 * (x2 - x));
			float2 y4 = new float2
			{
				x = num4 / 2f,
				y = num5 / 2f
			};
			float num6 = math.distance(a, y4);
			float num7 = math.distance(p, y4);
			return num6 - num7 > 1E-05f;
		}

		[IDTag(0)]
		internal static void BuildTriangles(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			if (WrappersManagerImpl.IsPatched(2974))
			{
				WrappersManagerImpl.GetPatch(2974).__Gen_Wrap_934(vertices, vertexCount, indices, indexCount, ref triangles, ref triangleCount, ref maxArea, ref avgArea, ref minArea);
				return;
			}
			for (int i = 0; i < indexCount; i += 3)
			{
				UTriangle uTriangle = default;
				int index = indices[i];
				int index2 = indices[i + 1];
				int index3 = indices[i + 2];
				uTriangle.va = vertices[index];
				uTriangle.vb = vertices[index2];
				uTriangle.vc = vertices[index3];
				uTriangle.c = CircumCircle(uTriangle);
				uTriangle.area = TriangleArea(uTriangle.va, uTriangle.vb, uTriangle.vc);
				maxArea = math.max(uTriangle.area, maxArea);
				minArea = math.min(uTriangle.area, minArea);
				avgArea += uTriangle.area;
				triangles[triangleCount++] = uTriangle;
			}
			avgArea /= triangleCount;
		}

		[IDTag(1)]
		internal static void BuildTriangles(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea, ref float maxEdge, ref float avgEdge, ref float minEdge)
		{
			if (WrappersManagerImpl.IsPatched(2984))
			{
				WrappersManagerImpl.GetPatch(2984).__Gen_Wrap_942(vertices, vertexCount, indices, indexCount, ref triangles, ref triangleCount, ref maxArea, ref avgArea, ref minArea, ref maxEdge, ref avgEdge, ref minEdge);
				return;
			}
			for (int i = 0; i < indexCount; i += 3)
			{
				UTriangle uTriangle = default;
				int index = indices[i];
				int index2 = indices[i + 1];
				int index3 = indices[i + 2];
				uTriangle.va = vertices[index];
				uTriangle.vb = vertices[index2];
				uTriangle.vc = vertices[index3];
				uTriangle.c = CircumCircle(uTriangle);
				uTriangle.area = TriangleArea(uTriangle.va, uTriangle.vb, uTriangle.vc);
				maxArea = math.max(uTriangle.area, maxArea);
				minArea = math.min(uTriangle.area, minArea);
				avgArea += uTriangle.area;
				float num = math.distance(uTriangle.va, uTriangle.vb);
				float num2 = math.distance(uTriangle.vb, uTriangle.vc);
				float num3 = math.distance(uTriangle.vc, uTriangle.va);
				maxEdge = math.max(num, maxEdge);
				maxEdge = math.max(num2, maxEdge);
				maxEdge = math.max(num3, maxEdge);
				minEdge = math.min(num, minEdge);
				minEdge = math.min(num2, minEdge);
				minEdge = math.min(num3, minEdge);
				avgEdge += num;
				avgEdge += num2;
				avgEdge += num3;
				triangles[triangleCount++] = uTriangle;
			}
			avgArea /= triangleCount;
			avgEdge /= indexCount;
		}

		internal static void BuildTrianglesAndEdges(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref NativeArray<int4> delaEdges, ref int delaEdgeCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			if (WrappersManagerImpl.IsPatched(2983))
			{
				WrappersManagerImpl.GetPatch(2983).__Gen_Wrap_941(vertices, vertexCount, indices, indexCount, ref triangles, ref triangleCount, ref delaEdges, ref delaEdgeCount, ref maxArea, ref avgArea, ref minArea);
				return;
			}
			for (int i = 0; i < indexCount; i += 3)
			{
				UTriangle uTriangle = default;
				int num = indices[i];
				int num2 = indices[i + 1];
				int num3 = indices[i + 2];
				uTriangle.va = vertices[num];
				uTriangle.vb = vertices[num2];
				uTriangle.vc = vertices[num3];
				uTriangle.c = CircumCircle(uTriangle);
				uTriangle.area = TriangleArea(uTriangle.va, uTriangle.vb, uTriangle.vc);
				maxArea = math.max(uTriangle.area, maxArea);
				minArea = math.min(uTriangle.area, minArea);
				avgArea += uTriangle.area;
				uTriangle.indices = new int3(num, num2, num3);
				delaEdges[delaEdgeCount++] = new int4(math.min(num, num2), math.max(num, num2), triangleCount, -1);
				delaEdges[delaEdgeCount++] = new int4(math.min(num2, num3), math.max(num2, num3), triangleCount, -1);
				delaEdges[delaEdgeCount++] = new int4(math.min(num3, num), math.max(num3, num), triangleCount, -1);
				triangles[triangleCount++] = uTriangle;
			}
			avgArea /= triangleCount;
		}

		private static void CopyGraph(NativeArray<float2> srcPoints, int srcPointCount, ref NativeArray<float2> dstPoints, ref int dstPointCount, NativeArray<int2> srcEdges, int srcEdgeCount, ref NativeArray<int2> dstEdges, ref int dstEdgeCount)
		{
			if (WrappersManagerImpl.IsPatched(3003))
			{
				WrappersManagerImpl.GetPatch(3003).__Gen_Wrap_959(srcPoints, srcPointCount, ref dstPoints, ref dstPointCount, srcEdges, srcEdgeCount, ref dstEdges, ref dstEdgeCount);
				return;
			}
			dstEdgeCount = srcEdgeCount;
			dstPointCount = srcPointCount;
			Copy(srcEdges, dstEdges, srcEdgeCount);
			Copy(srcPoints, dstPoints, srcPointCount);
		}

		private static void CopyGeometry(NativeArray<int> srcIndices, int srcIndexCount, ref NativeArray<int> dstIndices, ref int dstIndexCount, NativeArray<float2> srcVertices, int srcVertexCount, ref NativeArray<float2> dstVertices, ref int dstVertexCount)
		{
			if (WrappersManagerImpl.IsPatched(3004))
			{
				WrappersManagerImpl.GetPatch(3004).__Gen_Wrap_960(srcIndices, srcIndexCount, ref dstIndices, ref dstIndexCount, srcVertices, srcVertexCount, ref dstVertices, ref dstVertexCount);
				return;
			}
			dstIndexCount = srcIndexCount;
			dstVertexCount = srcVertexCount;
			Copy(srcIndices, dstIndices, srcIndexCount);
			Copy(srcVertices, dstVertices, srcVertexCount);
		}

		private static void TransferOutput(NativeArray<int2> srcEdges, int srcEdgeCount, ref NativeArray<int2> dstEdges, ref int dstEdgeCount, NativeArray<int> srcIndices, int srcIndexCount, ref NativeArray<int> dstIndices, ref int dstIndexCount, NativeArray<float2> srcVertices, int srcVertexCount, ref NativeArray<float2> dstVertices, ref int dstVertexCount)
		{
			if (WrappersManagerImpl.IsPatched(518))
			{
				WrappersManagerImpl.GetPatch(518).__Gen_Wrap_219(srcEdges, srcEdgeCount, ref dstEdges, ref dstEdgeCount, srcIndices, srcIndexCount, ref dstIndices, ref dstIndexCount, srcVertices, srcVertexCount, ref dstVertices, ref dstVertexCount);
				return;
			}
			dstEdgeCount = srcEdgeCount;
			dstIndexCount = srcIndexCount;
			dstVertexCount = srcVertexCount;
			Copy(srcEdges, dstEdges, srcEdgeCount);
			Copy(srcIndices, dstIndices, srcIndexCount);
			Copy(srcVertices, dstVertices, srcVertexCount);
		}

		private static void GraphConditioner(NativeArray<float2> points, ref NativeArray<float2> pgPoints, ref int pgPointCount, ref NativeArray<int2> pgEdges, ref int pgEdgeCount, bool resetTopology)
		{
			if (WrappersManagerImpl.IsPatched(3005))
			{
				WrappersManagerImpl.GetPatch(3005).__Gen_Wrap_961(points, ref pgPoints, ref pgPointCount, ref pgEdges, ref pgEdgeCount, resetTopology);
				return;
			}
			float2 float5 = new float2(float.PositiveInfinity, float.PositiveInfinity);
			float2 float6 = float2.zero;
			for (int i = 0; i < points.Length; i++)
			{
				float5 = math.min(points[i], float5);
				float6 = math.max(points[i], float6);
			}
			float2 float7 = (float6 - float5) * 0.5f;
			float num = 0.0001f;
			pgPointCount = ((!resetTopology) ? pgPointCount : 0);
			int num2 = pgPointCount;
			pgPoints[pgPointCount++] = new float2(float5.x, float5.y);
			pgPoints[pgPointCount++] = new float2(float5.x - num, float5.y + float7.y);
			pgPoints[pgPointCount++] = new float2(float5.x, float6.y);
			pgPoints[pgPointCount++] = new float2(float5.x + float7.x, float6.y + num);
			pgPoints[pgPointCount++] = new float2(float6.x, float6.y);
			pgPoints[pgPointCount++] = new float2(float6.x + num, float5.y + float7.y);
			pgPoints[pgPointCount++] = new float2(float6.x, float5.y);
			pgPoints[pgPointCount++] = new float2(float5.x + float7.x, float5.y - num);
			pgEdgeCount = 8;
			pgEdges[0] = new int2(num2, num2 + 1);
			pgEdges[1] = new int2(num2 + 1, num2 + 2);
			pgEdges[2] = new int2(num2 + 2, num2 + 3);
			pgEdges[3] = new int2(num2 + 3, num2 + 4);
			pgEdges[4] = new int2(num2 + 4, num2 + 5);
			pgEdges[5] = new int2(num2 + 5, num2 + 6);
			pgEdges[6] = new int2(num2 + 6, num2 + 7);
			pgEdges[7] = new int2(num2 + 7, num2);
		}

		private static void Reorder(int startVertexCount, int index, ref NativeArray<int> indices, ref int indexCount, ref NativeArray<float2> vertices, ref int vertexCount)
		{
			if (WrappersManagerImpl.IsPatched(3006))
			{
				WrappersManagerImpl.GetPatch(3006).__Gen_Wrap_962(startVertexCount, index, ref indices, ref indexCount, ref vertices, ref vertexCount);
				return;
			}
			bool flag = false;
			for (int i = 0; i < indexCount; i++)
			{
				if (indices[i] == index)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			vertexCount--;
			vertices[index] = vertices[vertexCount];
			for (int j = 0; j < indexCount; j++)
			{
				if (indices[j] == vertexCount)
				{
					indices[j] = index;
				}
			}
		}

		internal static void VertexCleanupConditioner(int startVertexCount, ref NativeArray<int> indices, ref int indexCount, ref NativeArray<float2> vertices, ref int vertexCount)
		{
			if (WrappersManagerImpl.IsPatched(3007))
			{
				WrappersManagerImpl.GetPatch(3007).__Gen_Wrap_963(startVertexCount, ref indices, ref indexCount, ref vertices, ref vertexCount);
				return;
			}
			for (int i = startVertexCount; i < vertexCount; i++)
			{
				Reorder(startVertexCount, i, ref indices, ref indexCount, ref vertices, ref vertexCount);
			}
		}

		public static float4 ConvexQuad(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount)
		{
			if (WrappersManagerImpl.IsPatched(3008))
			{
				return WrappersManagerImpl.GetPatch(3008).__Gen_Wrap_220(allocator, points, edges, ref outVertices, ref outVertexCount, ref outIndices, ref outIndexCount, ref outEdges, ref outEdgeCount);
			}
			float4 zero = float4.zero;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length < 3 || points.Length >= kMaxVertexCount)
			{
				return zero;
			}
			int pgEdgeCount = 0;
			int pgPointCount = 0;
			NativeArray<int2> pgEdges = new NativeArray<int2>(kMaxEdgeCount, allocator);
			NativeArray<float2> pgPoints = new NativeArray<float2>(kMaxVertexCount, allocator);
			GraphConditioner(points, ref pgPoints, ref pgPointCount, ref pgEdges, ref pgEdgeCount, resetTopology: true);
			Tessellator.Tessellate(allocator, pgPoints, pgPointCount, pgEdges, pgEdgeCount, ref outVertices, ref outVertexCount, ref outIndices, ref outIndexCount);
			pgPoints.Dispose();
			pgEdges.Dispose();
			return zero;
		}

		public static float4 Tessellate(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount)
		{
			if (WrappersManagerImpl.IsPatched(477))
			{
				return WrappersManagerImpl.GetPatch(477).__Gen_Wrap_220(allocator, points, edges, ref outVertices, ref outVertexCount, ref outIndices, ref outIndexCount, ref outEdges, ref outEdgeCount);
			}
			float4 zero = float4.zero;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length < 3 || points.Length >= kMaxVertexCount)
			{
				return zero;
			}
			bool flag = false;
			bool flag2 = false;
			int outputEdgeCount = 0;
			int outputPointCount = 0;
			NativeArray<int2> outputEdges = new NativeArray<int2>(edges.Length * 8, allocator);
			NativeArray<float2> outputPoints = new NativeArray<float2>(points.Length * 4, allocator);
			if (edges.Length != 0)
			{
				flag = PlanarGraph.Validate(allocator, points, points.Length, edges, edges.Length, ref outputPoints, ref outputPointCount, ref outputEdges, ref outputEdgeCount);
			}
			if (!flag)
			{
				outEdgeCount = edges.Length;
				outVertexCount = points.Length;
				Copy(edges, outEdges, edges.Length);
				Copy(points, outVertices, points.Length);
			}
			if (outputPointCount > 2 && outputEdgeCount > 2)
			{
				NativeArray<int> outputIndices = new NativeArray<int>(outputPointCount * 8, allocator);
				NativeArray<float2> outputVertices = new NativeArray<float2>(outputPointCount * 4, allocator);
				int indexCount = 0;
				int vertexCount = 0;
				if (Tessellator.Tessellate(allocator, outputPoints, outputPointCount, outputEdges, outputEdgeCount, ref outputVertices, ref vertexCount, ref outputIndices, ref indexCount))
				{
					TransferOutput(outputEdges, outputEdgeCount, ref outEdges, ref outEdgeCount, outputIndices, indexCount, ref outIndices, ref outIndexCount, outputVertices, vertexCount, ref outVertices, ref outVertexCount);
					if (flag2)
					{
						outEdgeCount = 0;
					}
				}
				outputVertices.Dispose();
				outputIndices.Dispose();
			}
			outputPoints.Dispose();
			outputEdges.Dispose();
			return zero;
		}

		public static float4 Subdivide(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount, float areaFactor, float targetArea, int refineIterations, int smoothenIterations)
		{
			if (WrappersManagerImpl.IsPatched(3009))
			{
				return WrappersManagerImpl.GetPatch(3009).__Gen_Wrap_964(allocator, points, edges, ref outVertices, ref outVertexCount, ref outIndices, ref outIndexCount, ref outEdges, ref outEdgeCount, areaFactor, targetArea, refineIterations, smoothenIterations);
			}
			float4 zero = float4.zero;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length < 3 || points.Length >= kMaxVertexCount || edges.Length == 0)
			{
				return zero;
			}
			int indexCount = 0;
			int vertexCount = 0;
			NativeArray<int> outputIndices = new NativeArray<int>(kMaxIndexCount, allocator);
			NativeArray<float2> outputVertices = new NativeArray<float2>(kMaxVertexCount, allocator);
			bool flag = Tessellator.Tessellate(allocator, points, points.Length, edges, edges.Length, ref outputVertices, ref vertexCount, ref outputIndices, ref indexCount);
			bool flag2 = false;
			bool flag3 = targetArea != 0f || areaFactor != 0f;
			if (flag & flag3)
			{
				float maxArea = 0f;
				float num = 0f;
				int dstEdgeCount = 0;
				int dstPointCount = 0;
				int dstIndexCount = 0;
				int dstVertexCount = 0;
				NativeArray<int2> dstEdges = new NativeArray<int2>(kMaxEdgeCount, allocator);
				NativeArray<float2> dstPoints = new NativeArray<float2>(kMaxVertexCount, allocator);
				NativeArray<int> dstIndices = new NativeArray<int>(kMaxIndexCount, allocator);
				NativeArray<float2> dstVertices = new NativeArray<float2>(kMaxVertexCount, allocator);
				zero.x = 0f;
				refineIterations = Math.Min(refineIterations, kMaxRefineIterations);
				if (targetArea != 0f)
				{
					num = targetArea / 10f;
					while (targetArea < (float)kMaxArea && refineIterations > 0)
					{
						CopyGraph(points, points.Length, ref dstPoints, ref dstPointCount, edges, edges.Length, ref dstEdges, ref dstEdgeCount);
						CopyGeometry(outputIndices, indexCount, ref dstIndices, ref dstIndexCount, outputVertices, vertexCount, ref dstVertices, ref dstVertexCount);
						flag2 = Refinery.Condition(allocator, areaFactor, targetArea, ref dstPoints, ref dstPointCount, ref dstEdges, ref dstEdgeCount, ref dstVertices, ref dstVertexCount, ref dstIndices, ref dstIndexCount, ref maxArea);
						if (flag2 && dstIndexCount > dstPointCount)
						{
							zero.x = areaFactor;
							TransferOutput(dstEdges, dstEdgeCount, ref outEdges, ref outEdgeCount, dstIndices, dstIndexCount, ref outIndices, ref outIndexCount, dstVertices, dstVertexCount, ref outVertices, ref outVertexCount);
							break;
						}
						flag2 = false;
						targetArea += num;
						refineIterations--;
					}
				}
				else if (areaFactor != 0f)
				{
					areaFactor = math.lerp(0.1f, 0.54f, (areaFactor - 0.05f) / 0.45f);
					num = areaFactor / 10f;
					while (areaFactor < 0.8f && refineIterations > 0)
					{
						CopyGraph(points, points.Length, ref dstPoints, ref dstPointCount, edges, edges.Length, ref dstEdges, ref dstEdgeCount);
						CopyGeometry(outputIndices, indexCount, ref dstIndices, ref dstIndexCount, outputVertices, vertexCount, ref dstVertices, ref dstVertexCount);
						flag2 = Refinery.Condition(allocator, areaFactor, targetArea, ref dstPoints, ref dstPointCount, ref dstEdges, ref dstEdgeCount, ref dstVertices, ref dstVertexCount, ref dstIndices, ref dstIndexCount, ref maxArea);
						if (flag2 && dstIndexCount > dstPointCount)
						{
							zero.x = areaFactor;
							TransferOutput(dstEdges, dstEdgeCount, ref outEdges, ref outEdgeCount, dstIndices, dstIndexCount, ref outIndices, ref outIndexCount, dstVertices, dstVertexCount, ref outVertices, ref outVertexCount);
							break;
						}
						flag2 = false;
						areaFactor += num;
						refineIterations--;
					}
				}
				if (flag2)
				{
					if (zero.x != 0f)
					{
						VertexCleanupConditioner(vertexCount, ref dstIndices, ref dstIndexCount, ref dstVertices, ref dstVertexCount);
					}
					zero.y = 0f;
					smoothenIterations = math.clamp(smoothenIterations, 0, kMaxSmoothenIterations);
					while (smoothenIterations > 0 && Smoothen.Condition(allocator, ref dstPoints, dstPointCount, dstEdges, dstEdgeCount, ref dstVertices, ref dstVertexCount, ref dstIndices, ref dstIndexCount))
					{
						zero.y = smoothenIterations;
						TransferOutput(dstEdges, dstEdgeCount, ref outEdges, ref outEdgeCount, dstIndices, dstIndexCount, ref outIndices, ref outIndexCount, dstVertices, dstVertexCount, ref outVertices, ref outVertexCount);
						smoothenIterations--;
					}
					if (zero.y != 0f)
					{
						VertexCleanupConditioner(vertexCount, ref outIndices, ref outIndexCount, ref outVertices, ref outVertexCount);
					}
				}
				dstVertices.Dispose();
				dstIndices.Dispose();
				dstPoints.Dispose();
				dstEdges.Dispose();
			}
			if (flag && !flag2)
			{
				TransferOutput(edges, edges.Length, ref outEdges, ref outEdgeCount, outputIndices, indexCount, ref outIndices, ref outIndexCount, outputVertices, vertexCount, ref outVertices, ref outVertexCount);
			}
			outputVertices.Dispose();
			outputIndices.Dispose();
			return zero;
		}
	}
}
