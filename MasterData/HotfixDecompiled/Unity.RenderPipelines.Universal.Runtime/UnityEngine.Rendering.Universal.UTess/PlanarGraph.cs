namespace UnityEngine.Rendering.Universal.UTess
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct PlanarGraph
	{
		private static readonly double kEpsilon = 1E-05;

		private static readonly int kMaxIntersectionTolerance = 4;

		internal unsafe static void RemoveDuplicateEdges(ref NativeArray<int2> edges, ref int edgeCount, NativeArray<int> duplicates, int duplicateCount)
		{
			if (WrappersManagerImpl.IsPatched(479))
			{
				WrappersManagerImpl.GetPatch(479).__Gen_Wrap_186(ref edges, ref edgeCount, duplicates, duplicateCount);
				return;
			}
			if (duplicateCount == 0)
			{
				for (int i = 0; i < edgeCount; i++)
				{
					int2 value = edges[i];
					value.x = math.min(edges[i].x, edges[i].y);
					value.y = math.max(edges[i].x, edges[i].y);
					edges[i] = value;
				}
			}
			else
			{
				for (int j = 0; j < edgeCount; j++)
				{
					int2 value2 = edges[j];
					int x = duplicates[value2.x];
					int y = duplicates[value2.y];
					value2.x = math.min(x, y);
					value2.y = math.max(x, y);
					edges[j] = value2;
				}
			}
			ModuleHandle.InsertionSort<int2, TessEdgeCompare>(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges), 0, edgeCount - 1, default);
			int num = 1;
			for (int k = 1; k < edgeCount; k++)
			{
				int2 int5 = edges[k - 1];
				int2 value3 = edges[k];
				if ((value3.x != int5.x || value3.y != int5.y) && value3.x != value3.y)
				{
					edges[num++] = value3;
				}
			}
			edgeCount = num;
		}

		internal static bool CheckCollinear(double2 a0, double2 a1, double2 b0, double2 b1)
		{
			if (WrappersManagerImpl.IsPatched(483))
			{
				return WrappersManagerImpl.GetPatch(483).__Gen_Wrap_188(a0, a1, b0, b1);
			}
			double2 double5 = a0;
			double2 double6 = a1;
			double2 double7 = b0;
			double2 double8 = b1;
			double num = (double6.y - double5.y) / (double6.x - double5.x);
			double num2 = (double7.y - double5.y) / (double7.x - double5.x);
			double num3 = (double8.y - double5.y) / (double8.x - double5.x);
			if ((!math.isinf(num) || !math.isinf(num2) || !math.isinf(num3)) && math.abs(num - num2) > kEpsilon)
			{
				return math.abs(num - num3) > kEpsilon;
			}
			return false;
		}

		[IDTag(0)]
		internal static bool LineLineIntersection(double2 a0, double2 a1, double2 b0, double2 b1)
		{
			if (WrappersManagerImpl.IsPatched(481))
			{
				return WrappersManagerImpl.GetPatch(481).__Gen_Wrap_188(a0, a1, b0, b1);
			}
			double num = ModuleHandle.OrientFastDouble(a0, b0, b1);
			double num2 = ModuleHandle.OrientFastDouble(a1, b0, b1);
			if ((num > kEpsilon && num2 > kEpsilon) || (num < 0.0 - kEpsilon && num2 < 0.0 - kEpsilon))
			{
				return false;
			}
			double num3 = ModuleHandle.OrientFastDouble(b0, a0, a1);
			double num4 = ModuleHandle.OrientFastDouble(b1, a0, a1);
			if ((num3 > kEpsilon && num4 > kEpsilon) || (num3 < 0.0 - kEpsilon && num4 < 0.0 - kEpsilon))
			{
				return false;
			}
			if (math.abs(num) < kEpsilon && math.abs(num2) < kEpsilon && math.abs(num3) < kEpsilon && math.abs(num4) < kEpsilon)
			{
				return CheckCollinear(a0, a1, b0, b1);
			}
			return true;
		}

		[IDTag(1)]
		internal static bool LineLineIntersection(double2 p1, double2 p2, double2 p3, double2 p4, ref double2 result)
		{
			if (WrappersManagerImpl.IsPatched(484))
			{
				return WrappersManagerImpl.GetPatch(484).__Gen_Wrap_189(p1, p2, p3, p4, ref result);
			}
			double num = p2.x - p1.x;
			double num2 = p2.y - p1.y;
			double num3 = p4.x - p3.x;
			double num4 = p4.y - p3.y;
			double num5 = num * num4 - num2 * num3;
			if (math.abs(num5) < kEpsilon)
			{
				return false;
			}
			double num6 = p3.x - p1.x;
			double num7 = p3.y - p1.y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			if (num8 >= 0.0 - kEpsilon && num8 <= 1.0 + kEpsilon)
			{
				result.x = p1.x + num8 * num;
				result.y = p1.y + num8 * num2;
				return true;
			}
			return false;
		}

		internal unsafe static bool CalculateEdgeIntersections(NativeArray<int2> edges, int edgeCount, NativeArray<double2> points, int pointCount, ref NativeArray<int2> results, ref NativeArray<double2> intersects, ref int resultCount)
		{
			if (WrappersManagerImpl.IsPatched(480))
			{
				return WrappersManagerImpl.GetPatch(480).__Gen_Wrap_190(edges, edgeCount, points, pointCount, ref results, ref intersects, ref resultCount);
			}
			resultCount = 0;
			for (int i = 0; i < edgeCount; i++)
			{
				for (int j = i + 1; j < edgeCount; j++)
				{
					int2 int5 = edges[i];
					int2 int6 = edges[j];
					if (int5.x == int6.x || int5.x == int6.y || int5.y == int6.x || int5.y == int6.y)
					{
						continue;
					}
					double2 double5 = points[int5.x];
					double2 double6 = points[int5.y];
					double2 double7 = points[int6.x];
					double2 double8 = points[int6.y];
					double2 result = double2.zero;
					if (LineLineIntersection(double5, double6, double7, double8) && LineLineIntersection(double5, double6, double7, double8, ref result))
					{
						if (resultCount >= intersects.Length)
						{
							return false;
						}
						intersects[resultCount] = result;
						results[resultCount++] = new int2(i, j);
					}
				}
			}
			if (resultCount > edgeCount * kMaxIntersectionTolerance)
			{
				return false;
			}
			ModuleHandle.InsertionSort<int2, IntersectionCompare>(comp: new IntersectionCompare
			{
				edges = edges,
				points = points
			}, array: NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(results), lo: 0, hi: resultCount - 1);
			return true;
		}

		internal static bool CalculateTJunctions(NativeArray<int2> edges, int edgeCount, NativeArray<double2> points, int pointCount, NativeArray<int2> results, ref int resultCount)
		{
			if (WrappersManagerImpl.IsPatched(485))
			{
				return WrappersManagerImpl.GetPatch(485).__Gen_Wrap_191(edges, edgeCount, points, pointCount, results, ref resultCount);
			}
			resultCount = 0;
			for (int i = 0; i < edgeCount; i++)
			{
				for (int j = 0; j < pointCount; j++)
				{
					int2 int5 = edges[i];
					if (int5.x == j || int5.y == j)
					{
						continue;
					}
					double2 a = points[int5.x];
					double2 a2 = points[int5.y];
					double2 b = points[j];
					double2 b2 = points[j];
					if (LineLineIntersection(a, a2, b, b2))
					{
						if (resultCount >= results.Length)
						{
							return false;
						}
						results[resultCount++] = new int2(i, j);
					}
				}
			}
			return true;
		}

		internal unsafe static bool CutEdges(ref NativeArray<double2> points, ref int pointCount, ref NativeArray<int2> edges, ref int edgeCount, ref NativeArray<int2> tJunctions, ref int tJunctionCount, NativeArray<int2> intersections, NativeArray<double2> intersects, int intersectionCount)
		{
			if (WrappersManagerImpl.IsPatched(486))
			{
				return WrappersManagerImpl.GetPatch(486).__Gen_Wrap_192(ref points, ref pointCount, ref edges, ref edgeCount, ref tJunctions, ref tJunctionCount, intersections, intersects, intersectionCount);
			}
			for (int i = 0; i < intersectionCount; i++)
			{
				int2 int5 = intersections[i];
				int x = int5.x;
				int y = int5.y;
				int2 zero = int2.zero;
				zero.x = x;
				zero.y = pointCount;
				tJunctions[tJunctionCount++] = zero;
				int2 zero2 = int2.zero;
				zero2.x = y;
				zero2.y = pointCount;
				tJunctions[tJunctionCount++] = zero2;
				if (pointCount >= points.Length)
				{
					return false;
				}
				points[pointCount++] = intersects[i];
			}
			ModuleHandle.InsertionSort<int2, TessJunctionCompare>(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions), 0, tJunctionCount - 1, default);
			for (int num = tJunctionCount - 1; num >= 0; num--)
			{
				int2 int6 = tJunctions[num];
				int x2 = int6.x;
				int2 value = edges[x2];
				int num2 = value.x;
				int num3 = value.y;
				double2 double5 = points[num2];
				double2 double6 = points[num3];
				if (double5.x - double6.x < 0.0 || (double5.x == double6.x && double5.y - double6.y < 0.0))
				{
					int num4 = num2;
					num2 = num3;
					num3 = num4;
				}
				value.x = num2;
				int x3 = (value.y = int6.y);
				edges[x2] = value;
				while (num > 0 && tJunctions[num - 1].x == x2)
				{
					int y2 = tJunctions[--num].y;
					int2 value2 = new int2
					{
						x = x3,
						y = y2
					};
					edges[edgeCount++] = value2;
					x3 = y2;
				}
				int2 value3 = new int2
				{
					x = x3,
					y = num3
				};
				edges[edgeCount++] = value3;
			}
			return true;
		}

		internal static void RemoveDuplicatePoints(ref NativeArray<double2> points, ref int pointCount, ref NativeArray<int> duplicates, ref int duplicateCount, Allocator allocator)
		{
			if (WrappersManagerImpl.IsPatched(487))
			{
				WrappersManagerImpl.GetPatch(487).__Gen_Wrap_197(ref points, ref pointCount, ref duplicates, ref duplicateCount, allocator);
				return;
			}
			TessLink link = TessLink.CreateLink(pointCount, allocator);
			for (int i = 0; i < pointCount; i++)
			{
				for (int j = i + 1; j < pointCount; j++)
				{
					if (math.distance(points[i], points[j]) < kEpsilon)
					{
						link.Link(i, j);
					}
				}
			}
			duplicateCount = 0;
			for (int k = 0; k < pointCount; k++)
			{
				int num = link.Find(k);
				if (num != k)
				{
					duplicateCount++;
					points[num] = math.min(points[k], points[num]);
				}
			}
			if (duplicateCount != 0)
			{
				int num2 = pointCount;
				pointCount = 0;
				for (int l = 0; l < num2; l++)
				{
					if (link.Find(l) == l)
					{
						duplicates[l] = pointCount;
						points[pointCount++] = points[l];
					}
					else
					{
						duplicates[l] = -1;
					}
				}
				for (int m = 0; m < num2; m++)
				{
					if (duplicates[m] < 0)
					{
						duplicates[m] = duplicates[link.Find(m)];
					}
				}
			}
			TessLink.DestroyLink(link);
		}

		internal static bool Validate(Allocator allocator, NativeArray<float2> inputPoints, int pointCount, NativeArray<int2> inputEdges, int edgeCount, ref NativeArray<float2> outputPoints, ref int outputPointCount, ref NativeArray<int2> outputEdges, ref int outputEdgeCount)
		{
			if (WrappersManagerImpl.IsPatched(478))
			{
				return WrappersManagerImpl.GetPatch(478).__Gen_Wrap_198(allocator, inputPoints, pointCount, inputEdges, edgeCount, ref outputPoints, ref outputPointCount, ref outputEdges, ref outputEdgeCount);
			}
			float num = 10000f;
			int num2 = edgeCount;
			bool flag = true;
			bool flag2 = false;
			NativeArray<int> duplicates = new NativeArray<int>(ModuleHandle.kMaxEdgeCount, allocator);
			NativeArray<int2> edges = new NativeArray<int2>(ModuleHandle.kMaxEdgeCount, allocator);
			NativeArray<int2> tJunctions = new NativeArray<int2>(ModuleHandle.kMaxEdgeCount, allocator);
			NativeArray<int2> results = new NativeArray<int2>(ModuleHandle.kMaxEdgeCount, allocator);
			NativeArray<double2> points = new NativeArray<double2>(pointCount * 8, allocator);
			NativeArray<double2> intersects = new NativeArray<double2>(pointCount * 8, allocator);
			for (int i = 0; i < pointCount; i++)
			{
				points[i] = inputPoints[i] * num;
			}
			ModuleHandle.Copy(inputEdges, edges, edgeCount);
			RemoveDuplicateEdges(ref edges, ref edgeCount, duplicates, 0);
			while (flag && --num2 > 0)
			{
				int resultCount = 0;
				flag2 = CalculateEdgeIntersections(edges, edgeCount, points, pointCount, ref results, ref intersects, ref resultCount);
				if (!flag2)
				{
					break;
				}
				int resultCount2 = 0;
				flag2 = CalculateTJunctions(edges, edgeCount, points, pointCount, tJunctions, ref resultCount2);
				if (!flag2)
				{
					break;
				}
				flag2 = CutEdges(ref points, ref pointCount, ref edges, ref edgeCount, ref tJunctions, ref resultCount2, results, intersects, resultCount);
				if (!flag2)
				{
					break;
				}
				int duplicateCount = 0;
				RemoveDuplicatePoints(ref points, ref pointCount, ref duplicates, ref duplicateCount, allocator);
				RemoveDuplicateEdges(ref edges, ref edgeCount, duplicates, duplicateCount);
				flag = resultCount != 0 || resultCount2 != 0;
			}
			if (flag2)
			{
				outputEdgeCount = edgeCount;
				outputPointCount = pointCount;
				ModuleHandle.Copy(edges, outputEdges, edgeCount);
				for (int j = 0; j < pointCount; j++)
				{
					outputPoints[j] = new float2((float)(points[j].x / (double)num), (float)(points[j].y / (double)num));
				}
			}
			edges.Dispose();
			points.Dispose();
			intersects.Dispose();
			duplicates.Dispose();
			tJunctions.Dispose();
			results.Dispose();
			if (flag2)
			{
				return num2 > 0;
			}
			return false;
		}
	}
}
