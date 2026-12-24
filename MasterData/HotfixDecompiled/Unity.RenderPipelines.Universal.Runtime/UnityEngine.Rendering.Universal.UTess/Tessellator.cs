namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct Tessellator
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestHullPointL : ICondition2<UHull, float2>
		{
			public bool Test(UHull h, float2 p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2987))
				{
					return WrappersManagerImpl.GetPatch(2987).__Gen_Wrap_946(ref this, h, p, ref t);
				}
				t = ModuleHandle.OrientFast(h.a, h.b, p);
				return t < 0f;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestHullPointU : ICondition2<UHull, float2>
		{
			public bool Test(UHull h, float2 p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2988))
				{
					return WrappersManagerImpl.GetPatch(2988).__Gen_Wrap_947(ref this, h, p, ref t);
				}
				t = ModuleHandle.OrientFast(h.a, h.b, p);
				return t > 0f;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestHullEventLe : ICondition2<UHull, UEvent>
		{
			public bool Test(UHull h, UEvent p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2989))
				{
					return WrappersManagerImpl.GetPatch(2989).__Gen_Wrap_948(ref this, h, p, ref t);
				}
				t = FindSplit(h, p);
				return t <= 0f;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestHullEventE : ICondition2<UHull, UEvent>
		{
			public bool Test(UHull h, UEvent p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2990))
				{
					return WrappersManagerImpl.GetPatch(2990).__Gen_Wrap_949(ref this, h, p, ref t);
				}
				t = FindSplit(h, p);
				return t == 0f;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestEdgePointE : ICondition2<int2, int2>
		{
			public bool Test(int2 h, int2 p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2991))
				{
					return WrappersManagerImpl.GetPatch(2991).__Gen_Wrap_950(ref this, h, p, ref t);
				}
				t = default(TessEdgeCompare).Compare(h, p);
				return t == 0f;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct TestCellE : ICondition2<int3, int3>
		{
			public bool Test(int3 h, int3 p, ref float t)
			{
				if (WrappersManagerImpl.IsPatched(2992))
				{
					return WrappersManagerImpl.GetPatch(2992).__Gen_Wrap_952(ref this, h, p, ref t);
				}
				t = default(TessCellCompare).Compare(h, p);
				return t == 0f;
			}
		}

		private NativeArray<int2> m_Edges;

		private NativeArray<UStar> m_Stars;

		private NativeArray<int3> m_Cells;

		private int m_CellCount;

		private NativeArray<int> m_ILArray;

		private NativeArray<int> m_IUArray;

		private NativeArray<int> m_SPArray;

		private int m_NumEdges;

		private int m_NumHulls;

		private int m_NumPoints;

		private int m_StarCount;

		private NativeArray<int> m_Flags;

		private NativeArray<int> m_Neighbors;

		private NativeArray<int> m_Constraints;

		private Allocator m_Allocator;

		private static float FindSplit(UHull hull, UEvent edge)
		{
			if (WrappersManagerImpl.IsPatched(2985))
			{
				return WrappersManagerImpl.GetPatch(2985).__Gen_Wrap_944(hull, edge);
			}
			float num = 0f;
			num = ((!(hull.a.x < edge.a.x)) ? ModuleHandle.OrientFast(edge.b, edge.a, hull.a) : ModuleHandle.OrientFast(hull.a, hull.b, edge.a));
			if (0f != num)
			{
				return num;
			}
			num = ((!(edge.b.x < hull.b.x)) ? ModuleHandle.OrientFast(edge.b, edge.a, hull.b) : ModuleHandle.OrientFast(hull.a, hull.b, edge.b));
			if (0f != num)
			{
				return num;
			}
			return hull.idx - edge.idx;
		}

		private void SetAllocator(Allocator allocator)
		{
			if (WrappersManagerImpl.IsPatched(493))
			{
				WrappersManagerImpl.GetPatch(493).__Gen_Wrap_199(ref this, allocator);
			}
			else
			{
				m_Allocator = allocator;
			}
		}

		private bool AddPoint(NativeArray<UHull> hulls, int hullCount, NativeArray<float2> points, float2 p, int idx)
		{
			if (WrappersManagerImpl.IsPatched(495))
			{
				return WrappersManagerImpl.GetPatch(495).__Gen_Wrap_201(ref this, hulls, hullCount, points, p, idx);
			}
			int lower = ModuleHandle.GetLower<UHull, float2, TestHullPointL>(hulls, hullCount, p, default);
			int upper = ModuleHandle.GetUpper<UHull, float2, TestHullPointU>(hulls, hullCount, p, default);
			if (lower < 0 || upper < 0)
			{
				return false;
			}
			for (int i = lower; i < upper; i++)
			{
				UHull value = hulls[i];
				int num = value.ilcount;
				while (num > 1 && ModuleHandle.OrientFast(points[value.ilarray[num - 2]], points[value.ilarray[num - 1]], p) > 0f)
				{
					int3 value2 = new int3
					{
						x = value.ilarray[num - 1],
						y = value.ilarray[num - 2],
						z = idx
					};
					m_Cells[m_CellCount++] = value2;
					num--;
				}
				value.ilcount = num + 1;
				if (value.ilcount > value.ilarray.Length)
				{
					return false;
				}
				value.ilarray[num] = idx;
				num = value.iucount;
				while (num > 1 && ModuleHandle.OrientFast(points[value.iuarray[num - 2]], points[value.iuarray[num - 1]], p) < 0f)
				{
					int3 value3 = new int3
					{
						x = value.iuarray[num - 2],
						y = value.iuarray[num - 1],
						z = idx
					};
					m_Cells[m_CellCount++] = value3;
					num--;
				}
				value.iucount = num + 1;
				if (value.iucount > value.iuarray.Length)
				{
					return false;
				}
				value.iuarray[num] = idx;
				hulls[i] = value;
			}
			return true;
		}

		private static void InsertHull(NativeArray<UHull> Hulls, int Pos, ref int Count, UHull Value)
		{
			if (WrappersManagerImpl.IsPatched(498))
			{
				WrappersManagerImpl.GetPatch(498).__Gen_Wrap_202(Hulls, Pos, ref Count, Value);
			}
			else if (Count < Hulls.Length - 1)
			{
				for (int num = Count; num > Pos; num--)
				{
					Hulls[num] = Hulls[num - 1];
				}
				Hulls[Pos] = Value;
				Count++;
			}
		}

		private static void EraseHull(NativeArray<UHull> Hulls, int Pos, ref int Count)
		{
			if (WrappersManagerImpl.IsPatched(500))
			{
				WrappersManagerImpl.GetPatch(500).__Gen_Wrap_204(Hulls, Pos, ref Count);
			}
			else if (Count < Hulls.Length)
			{
				for (int i = Pos; i < Count - 1; i++)
				{
					Hulls[i] = Hulls[i + 1];
				}
				Count--;
			}
		}

		private bool SplitHulls(NativeArray<UHull> hulls, ref int hullCount, NativeArray<float2> points, UEvent evt)
		{
			if (WrappersManagerImpl.IsPatched(497))
			{
				return WrappersManagerImpl.GetPatch(497).__Gen_Wrap_203(ref this, hulls, ref hullCount, points, evt);
			}
			int lower = ModuleHandle.GetLower<UHull, UEvent, TestHullEventLe>(hulls, hullCount, evt, default);
			if (lower < 0)
			{
				return false;
			}
			UHull value = hulls[lower];
			UHull value2 = default;
			value2.a = evt.a;
			value2.b = evt.b;
			value2.idx = evt.idx;
			int value3 = value.iuarray[value.iucount - 1];
			value2.iuarray = new ArraySlice<int>(m_IUArray, value2.idx * m_NumHulls, m_NumHulls);
			value2.iucount = value.iucount;
			for (int i = 0; i < value2.iucount; i++)
			{
				value2.iuarray[i] = value.iuarray[i];
			}
			value.iuarray[0] = value3;
			value.iucount = 1;
			hulls[lower] = value;
			value2.ilarray = new ArraySlice<int>(m_ILArray, value2.idx * m_NumHulls, m_NumHulls);
			value2.ilarray[0] = value3;
			value2.ilcount = 1;
			InsertHull(hulls, lower + 1, ref hullCount, value2);
			return true;
		}

		private bool MergeHulls(NativeArray<UHull> hulls, ref int hullCount, NativeArray<float2> points, UEvent evt)
		{
			if (WrappersManagerImpl.IsPatched(499))
			{
				return WrappersManagerImpl.GetPatch(499).__Gen_Wrap_203(ref this, hulls, ref hullCount, points, evt);
			}
			float2 a = evt.a;
			evt.a = evt.b;
			evt.b = a;
			int equal = ModuleHandle.GetEqual<UHull, UEvent, TestHullEventE>(hulls, hullCount, evt, default);
			if (equal < 0)
			{
				return false;
			}
			UHull uHull = hulls[equal];
			UHull value = hulls[equal - 1];
			value.iucount = uHull.iucount;
			for (int i = 0; i < value.iucount; i++)
			{
				value.iuarray[i] = uHull.iuarray[i];
			}
			hulls[equal - 1] = value;
			EraseHull(hulls, equal, ref hullCount);
			return true;
		}

		private static void InsertUniqueEdge(NativeArray<int2> edges, int2 e, ref int edgeCount)
		{
			if (WrappersManagerImpl.IsPatched(503))
			{
				WrappersManagerImpl.GetPatch(503).__Gen_Wrap_207(edges, e, ref edgeCount);
				return;
			}
			TessEdgeCompare tessEdgeCompare = default;
			bool flag = true;
			int num = 0;
			while (flag && num < edgeCount)
			{
				if (tessEdgeCompare.Compare(e, edges[num]) == 0)
				{
					flag = false;
				}
				num++;
			}
			if (flag)
			{
				edges[edgeCount++] = e;
			}
		}

		private unsafe void PrepareDelaunay(NativeArray<int2> edges, int edgeCount)
		{
			if (WrappersManagerImpl.IsPatched(502))
			{
				WrappersManagerImpl.GetPatch(502).__Gen_Wrap_208(ref this, edges, edgeCount);
				return;
			}
			m_StarCount = m_CellCount * 3;
			m_Stars = new NativeArray<UStar>(m_StarCount, m_Allocator);
			m_SPArray = new NativeArray<int>(m_StarCount * m_StarCount, m_Allocator);
			int edgeCount2 = 0;
			NativeArray<int2> edges2 = new NativeArray<int2>(m_StarCount, m_Allocator);
			for (int i = 0; i < edgeCount; i++)
			{
				int2 int5 = edges[i];
				int5.x = ((edges[i].x < edges[i].y) ? edges[i].x : edges[i].y);
				int5.y = ((edges[i].x > edges[i].y) ? edges[i].x : edges[i].y);
				edges[i] = int5;
				InsertUniqueEdge(edges2, int5, ref edgeCount2);
			}
			m_Edges = new NativeArray<int2>(edgeCount2, m_Allocator);
			for (int j = 0; j < edgeCount2; j++)
			{
				m_Edges[j] = edges2[j];
			}
			edges2.Dispose();
			ModuleHandle.InsertionSort<int2, TessEdgeCompare>(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Edges), 0, m_Edges.Length - 1, default);
			for (int k = 0; k < m_StarCount; k++)
			{
				UStar value = m_Stars[k];
				value.points = new ArraySlice<int>(m_SPArray, k * m_StarCount, m_StarCount);
				value.pointCount = 0;
				m_Stars[k] = value;
			}
			for (int l = 0; l < m_CellCount; l++)
			{
				int x = m_Cells[l].x;
				int y = m_Cells[l].y;
				int z = m_Cells[l].z;
				UStar value2 = m_Stars[x];
				UStar value3 = m_Stars[y];
				UStar value4 = m_Stars[z];
				value2.points[value2.pointCount++] = y;
				value2.points[value2.pointCount++] = z;
				value3.points[value3.pointCount++] = z;
				value3.points[value3.pointCount++] = x;
				value4.points[value4.pointCount++] = x;
				value4.points[value4.pointCount++] = y;
				m_Stars[x] = value2;
				m_Stars[y] = value3;
				m_Stars[z] = value4;
			}
		}

		private int OppositeOf(int a, int b)
		{
			if (WrappersManagerImpl.IsPatched(508))
			{
				return WrappersManagerImpl.GetPatch(508).__Gen_Wrap_209(ref this, a, b);
			}
			ArraySlice<int> points = m_Stars[b].points;
			int i = 1;
			for (int pointCount = m_Stars[b].pointCount; i < pointCount; i += 2)
			{
				if (points[i] == a)
				{
					return points[i - 1];
				}
			}
			return -1;
		}

		private int FindConstraint(int a, int b)
		{
			if (WrappersManagerImpl.IsPatched(505))
			{
				return WrappersManagerImpl.GetPatch(505).__Gen_Wrap_209(ref this, a, b);
			}
			int2 check = default;
			check.x = ((a < b) ? a : b);
			check.y = ((a > b) ? a : b);
			return ModuleHandle.GetEqual<int2, int2, TestEdgePointE>(m_Edges, m_Edges.Length, check, default);
		}

		private void AddTriangle(int i, int j, int k)
		{
			if (WrappersManagerImpl.IsPatched(511))
			{
				WrappersManagerImpl.GetPatch(511).__Gen_Wrap_211(ref this, i, j, k);
				return;
			}
			UStar value = m_Stars[i];
			UStar value2 = m_Stars[j];
			UStar value3 = m_Stars[k];
			value.points[value.pointCount++] = j;
			value.points[value.pointCount++] = k;
			value2.points[value2.pointCount++] = k;
			value2.points[value2.pointCount++] = i;
			value3.points[value3.pointCount++] = i;
			value3.points[value3.pointCount++] = j;
			m_Stars[i] = value;
			m_Stars[j] = value2;
			m_Stars[k] = value3;
		}

		private void RemovePair(int r, int j, int k)
		{
			if (WrappersManagerImpl.IsPatched(510))
			{
				WrappersManagerImpl.GetPatch(510).__Gen_Wrap_211(ref this, r, j, k);
				return;
			}
			UStar value = m_Stars[r];
			ArraySlice<int> points = value.points;
			int i = 1;
			for (int pointCount = value.pointCount; i < pointCount; i += 2)
			{
				if (points[i - 1] == j && points[i] == k)
				{
					points[i - 1] = points[pointCount - 2];
					points[i] = points[pointCount - 1];
					value.points = points;
					value.pointCount -= 2;
					m_Stars[r] = value;
					break;
				}
			}
		}

		private void RemoveTriangle(int i, int j, int k)
		{
			if (WrappersManagerImpl.IsPatched(509))
			{
				WrappersManagerImpl.GetPatch(509).__Gen_Wrap_211(ref this, i, j, k);
				return;
			}
			RemovePair(i, j, k);
			RemovePair(j, k, i);
			RemovePair(k, i, j);
		}

		private void EdgeFlip(int i, int j)
		{
			if (WrappersManagerImpl.IsPatched(507))
			{
				WrappersManagerImpl.GetPatch(507).__Gen_Wrap_212(ref this, i, j);
				return;
			}
			int num = OppositeOf(i, j);
			int num2 = OppositeOf(j, i);
			RemoveTriangle(i, j, num);
			RemoveTriangle(j, i, num2);
			AddTriangle(i, num2, num);
			AddTriangle(j, num, num2);
		}

		private bool Flip(NativeArray<float2> points, ref NativeArray<int> stack, ref int stackCount, int a, int b, int x)
		{
			if (WrappersManagerImpl.IsPatched(512))
			{
				return WrappersManagerImpl.GetPatch(512).__Gen_Wrap_213(ref this, points, ref stack, ref stackCount, a, b, x);
			}
			int num = OppositeOf(a, b);
			if (num < 0)
			{
				return true;
			}
			if (b < a)
			{
				int num2 = a;
				a = b;
				b = num2;
				int num3 = x;
				x = num;
				num = num3;
			}
			if (FindConstraint(a, b) != -1)
			{
				return true;
			}
			if (ModuleHandle.IsInsideCircle(points[a], points[b], points[x], points[num]))
			{
				if (2 + stackCount >= stack.Length)
				{
					return false;
				}
				stack[stackCount++] = a;
				stack[stackCount++] = b;
			}
			return true;
		}

		private NativeArray<int3> GetCells(ref int count)
		{
			if (WrappersManagerImpl.IsPatched(515))
			{
				return WrappersManagerImpl.GetPatch(515).__Gen_Wrap_215(ref this, ref count);
			}
			NativeArray<int3> result = new NativeArray<int3>(m_NumPoints * (m_NumPoints + 1), m_Allocator);
			count = 0;
			int i = 0;
			for (int length = m_Stars.Length; i < length; i++)
			{
				ArraySlice<int> points = m_Stars[i].points;
				int j = 0;
				for (int pointCount = m_Stars[i].pointCount; j < pointCount; j += 2)
				{
					int num = points[j];
					int num2 = points[j + 1];
					if (i < math.min(num, num2))
					{
						int3 value = new int3
						{
							x = i,
							y = num,
							z = num2
						};
						result[count++] = value;
					}
				}
			}
			return result;
		}

		internal bool ApplyDelaunay(NativeArray<float2> points, NativeArray<int2> edges)
		{
			if (WrappersManagerImpl.IsPatched(501))
			{
				return WrappersManagerImpl.GetPatch(501).__Gen_Wrap_214(ref this, points, edges);
			}
			if (m_CellCount == 0)
			{
				return false;
			}
			NativeArray<int> stack = new NativeArray<int>(m_NumPoints * (m_NumPoints + 1), m_Allocator);
			int stackCount = 0;
			bool flag = true;
			PrepareDelaunay(edges, m_NumEdges);
			int num = 0;
			while (flag && num < m_NumPoints)
			{
				UStar uStar = m_Stars[num];
				for (int i = 1; i < uStar.pointCount; i += 2)
				{
					int num2 = uStar.points[i];
					if (num2 < num || FindConstraint(num, num2) >= 0)
					{
						continue;
					}
					int index = uStar.points[i - 1];
					int num3 = -1;
					for (int j = 1; j < uStar.pointCount; j += 2)
					{
						if (uStar.points[j - 1] == num2)
						{
							num3 = uStar.points[j];
							break;
						}
					}
					if (num3 >= 0 && ModuleHandle.IsInsideCircle(points[num], points[num2], points[index], points[num3]))
					{
						if (2 + stackCount >= stack.Length)
						{
							flag = false;
							break;
						}
						stack[stackCount++] = num;
						stack[stackCount++] = num2;
					}
				}
				num++;
			}
			int num4 = m_NumPoints * m_NumPoints;
			while ((stackCount > 0) & flag)
			{
				int num5 = stack[stackCount - 1];
				stackCount--;
				int num6 = stack[stackCount - 1];
				stackCount--;
				int num7 = -1;
				int num8 = -1;
				UStar uStar2 = m_Stars[num6];
				for (int k = 1; k < uStar2.pointCount; k += 2)
				{
					int num9 = uStar2.points[k - 1];
					int num10 = uStar2.points[k];
					if (num9 == num5)
					{
						num8 = num10;
					}
					else if (num10 == num5)
					{
						num7 = num9;
					}
				}
				if (num7 >= 0 && num8 >= 0 && ModuleHandle.IsInsideCircle(points[num6], points[num5], points[num7], points[num8]))
				{
					EdgeFlip(num6, num5);
					flag = Flip(points, ref stack, ref stackCount, num7, num6, num8) && Flip(points, ref stack, ref stackCount, num6, num8, num7) && Flip(points, ref stack, ref stackCount, num8, num5, num7) && Flip(points, ref stack, ref stackCount, num5, num7, num8) && --num4 > 0;
				}
			}
			stack.Dispose();
			return flag;
		}

		private int FindNeighbor(NativeArray<int3> cells, int count, int a, int b, int c)
		{
			if (WrappersManagerImpl.IsPatched(516))
			{
				return WrappersManagerImpl.GetPatch(516).__Gen_Wrap_216(ref this, cells, count, a, b, c);
			}
			int num = a;
			int y = b;
			int z = c;
			if (b < c)
			{
				if (b < a)
				{
					num = b;
					y = c;
					z = a;
				}
			}
			else if (c < a)
			{
				num = c;
				y = a;
				z = b;
			}
			if (num < 0)
			{
				return -1;
			}
			int3 check = default;
			check.x = num;
			check.y = y;
			check.z = z;
			return ModuleHandle.GetEqual<int3, int3, TestCellE>(cells, count, check, default);
		}

		private unsafe NativeArray<int3> Constrain(ref int count)
		{
			if (WrappersManagerImpl.IsPatched(514))
			{
				return WrappersManagerImpl.GetPatch(514).__Gen_Wrap_215(ref this, ref count);
			}
			NativeArray<int3> cells = GetCells(ref count);
			int num = count;
			for (int i = 0; i < num; i++)
			{
				int3 value = cells[i];
				int x = value.x;
				int y = value.y;
				int z = value.z;
				if (y < z)
				{
					if (y < x)
					{
						value.x = y;
						value.y = z;
						value.z = x;
					}
				}
				else if (z < x)
				{
					value.x = z;
					value.y = x;
					value.z = y;
				}
				cells[i] = value;
			}
			ModuleHandle.InsertionSort<int3, TessCellCompare>(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells), 0, m_CellCount - 1, default);
			m_Flags = new NativeArray<int>(num, m_Allocator);
			m_Neighbors = new NativeArray<int>(num * 3, m_Allocator);
			m_Constraints = new NativeArray<int>(num * 3, m_Allocator);
			NativeArray<int> nativeArray = new NativeArray<int>(num * 3, m_Allocator);
			NativeArray<int> nativeArray2 = new NativeArray<int>(num * 3, m_Allocator);
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < num; j++)
			{
				int3 int5 = cells[j];
				for (int k = 0; k < 3; k++)
				{
					int num5 = k;
					int num6 = (k + 1) % 3;
					if (num5 != 0)
					{
						num5 = ((k == 1) ? int5.y : int5.z);
					}
					else
					{
						num5 = int5.x;
					}
					num6 = num6 switch
					{
						1 => int5.y, 
						0 => int5.x, 
						_ => int5.z, 
					};
					int c = OppositeOf(num6, num5);
					int num7 = (m_Neighbors[3 * j + k] = FindNeighbor(cells, count, num6, num5, c));
					int num9 = num7;
					num7 = (m_Constraints[3 * j + k] = ((-1 != FindConstraint(num5, num6)) ? 1 : 0));
					int num11 = num7;
					if (num9 < 0)
					{
						if (num11 != 0)
						{
							nativeArray[num3++] = j;
							continue;
						}
						nativeArray2[num4++] = j;
						m_Flags[j] = 1;
					}
				}
			}
			while (num4 > 0 || num3 > 0)
			{
				while (num4 > 0)
				{
					int num12 = nativeArray2[num4 - 1];
					num4--;
					if (m_Flags[num12] == -num2)
					{
						continue;
					}
					m_Flags[num12] = num2;
					_ = cells[num12];
					for (int l = 0; l < 3; l++)
					{
						int num13 = m_Neighbors[3 * num12 + l];
						if (num13 >= 0 && m_Flags[num13] == 0)
						{
							if (m_Constraints[3 * num12 + l] != 0)
							{
								nativeArray[num3++] = num13;
								continue;
							}
							nativeArray2[num4++] = num13;
							m_Flags[num13] = num2;
						}
					}
				}
				for (int m = 0; m < num3; m++)
				{
					nativeArray2[m] = nativeArray[m];
				}
				num4 = num3;
				num3 = 0;
				num2 = -num2;
			}
			nativeArray2.Dispose();
			nativeArray.Dispose();
			return cells;
		}

		internal NativeArray<int3> RemoveExterior(ref int cellCount)
		{
			if (WrappersManagerImpl.IsPatched(513))
			{
				return WrappersManagerImpl.GetPatch(513).__Gen_Wrap_215(ref this, ref cellCount);
			}
			int count = 0;
			NativeArray<int3> nativeArray = Constrain(ref count);
			NativeArray<int3> result = new NativeArray<int3>(count, m_Allocator);
			cellCount = 0;
			for (int i = 0; i < count; i++)
			{
				if (m_Flags[i] == -1)
				{
					result[cellCount++] = nativeArray[i];
				}
			}
			nativeArray.Dispose();
			return result;
		}

		internal NativeArray<int3> RemoveInterior(int cellCount)
		{
			if (WrappersManagerImpl.IsPatched(2986))
			{
				return WrappersManagerImpl.GetPatch(2986).__Gen_Wrap_945(ref this, cellCount);
			}
			int count = 0;
			NativeArray<int3> nativeArray = Constrain(ref count);
			NativeArray<int3> result = new NativeArray<int3>(count, m_Allocator);
			cellCount = 0;
			for (int i = 0; i < count; i++)
			{
				if (m_Flags[i] == 1)
				{
					result[cellCount++] = nativeArray[i];
				}
			}
			nativeArray.Dispose();
			return result;
		}

		internal unsafe bool Triangulate(NativeArray<float2> points, int pointCount, NativeArray<int2> edges, int edgeCount)
		{
			if (WrappersManagerImpl.IsPatched(494))
			{
				return WrappersManagerImpl.GetPatch(494).__Gen_Wrap_205(ref this, points, pointCount, edges, edgeCount);
			}
			m_NumEdges = edgeCount;
			m_NumHulls = edgeCount * 2;
			m_NumPoints = pointCount;
			m_CellCount = 0;
			m_Cells = new NativeArray<int3>(ModuleHandle.kMaxTriangleCount, m_Allocator);
			m_ILArray = new NativeArray<int>(m_NumHulls * (m_NumHulls + 1), m_Allocator);
			m_IUArray = new NativeArray<int>(m_NumHulls * (m_NumHulls + 1), m_Allocator);
			NativeArray<UHull> hulls = new NativeArray<UHull>(m_NumPoints * 8, m_Allocator);
			int hullCount = 0;
			NativeArray<UEvent> nativeArray = new NativeArray<UEvent>(m_NumPoints + m_NumEdges * 2, m_Allocator);
			int num = 0;
			for (int i = 0; i < m_NumPoints; i++)
			{
				UEvent value = new UEvent
				{
					a = points[i],
					b = default,
					idx = i,
					type = 0
				};
				nativeArray[num++] = value;
			}
			for (int j = 0; j < m_NumEdges; j++)
			{
				int2 int5 = edges[j];
				float2 float5 = points[int5.x];
				float2 float6 = points[int5.y];
				if (float5.x < float6.x)
				{
					UEvent value2 = new UEvent
					{
						a = float5,
						b = float6,
						idx = j,
						type = 2
					};
					UEvent value3 = new UEvent
					{
						a = float6,
						b = float5,
						idx = j,
						type = 1
					};
					nativeArray[num++] = value2;
					nativeArray[num++] = value3;
				}
				else if (float5.x > float6.x)
				{
					UEvent value4 = new UEvent
					{
						a = float6,
						b = float5,
						idx = j,
						type = 2
					};
					UEvent value5 = new UEvent
					{
						a = float5,
						b = float6,
						idx = j,
						type = 1
					};
					nativeArray[num++] = value4;
					nativeArray[num++] = value5;
				}
			}
			ModuleHandle.InsertionSort<UEvent, TessEventCompare>(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray), 0, num - 1, default);
			bool flag = true;
			float x = nativeArray[0].a.x - (1f + math.abs(nativeArray[0].a.x)) * math.pow(2f, -16f);
			UHull value6 = default;
			value6.a.x = x;
			value6.a.y = 1f;
			value6.b.x = x;
			value6.b.y = 0f;
			value6.idx = -1;
			value6.ilarray = new ArraySlice<int>(m_ILArray, m_NumHulls * m_NumHulls, m_NumHulls);
			value6.iuarray = new ArraySlice<int>(m_IUArray, m_NumHulls * m_NumHulls, m_NumHulls);
			value6.ilcount = 0;
			value6.iucount = 0;
			hulls[hullCount++] = value6;
			int k = 0;
			for (int num2 = num; k < num2; k++)
			{
				flag = nativeArray[k].type switch
				{
					0 => AddPoint(hulls, hullCount, points, nativeArray[k].a, nativeArray[k].idx), 
					2 => SplitHulls(hulls, ref hullCount, points, nativeArray[k]), 
					_ => MergeHulls(hulls, ref hullCount, points, nativeArray[k]), 
				};
				if (!flag)
				{
					break;
				}
			}
			nativeArray.Dispose();
			hulls.Dispose();
			return flag;
		}

		internal static bool Tessellate(Allocator allocator, NativeArray<float2> pgPoints, int pgPointCount, NativeArray<int2> pgEdges, int pgEdgeCount, ref NativeArray<float2> outputVertices, ref int vertexCount, ref NativeArray<int> outputIndices, ref int indexCount)
		{
			if (WrappersManagerImpl.IsPatched(492))
			{
				return WrappersManagerImpl.GetPatch(492).__Gen_Wrap_218(allocator, pgPoints, pgPointCount, pgEdges, pgEdgeCount, ref outputVertices, ref vertexCount, ref outputIndices, ref indexCount);
			}
			Tessellator tessellator = default;
			tessellator.SetAllocator(allocator);
			int num = 0;
			int cellCount = 0;
			bool flag = true;
			flag = tessellator.Triangulate(pgPoints, pgPointCount, pgEdges, pgEdgeCount) && tessellator.ApplyDelaunay(pgPoints, pgEdges);
			if (flag)
			{
				NativeArray<int3> nativeArray = tessellator.RemoveExterior(ref cellCount);
				for (int i = 0; i < cellCount; i++)
				{
					ushort num2 = (ushort)nativeArray[i].x;
					ushort num3 = (ushort)nativeArray[i].y;
					ushort num4 = (ushort)nativeArray[i].z;
					if (num2 != num3 && num3 != num4 && num2 != num4)
					{
						outputIndices[indexCount++] = num2;
						outputIndices[indexCount++] = num4;
						outputIndices[indexCount++] = num3;
					}
					num = math.max(math.max(math.max(nativeArray[i].x, nativeArray[i].y), nativeArray[i].z), num);
				}
				num = ((num != 0) ? (num + 1) : 0);
				for (int j = 0; j < num; j++)
				{
					outputVertices[vertexCount++] = pgPoints[j];
				}
				nativeArray.Dispose();
			}
			tessellator.Cleanup();
			return flag;
		}

		internal void Cleanup()
		{
			if (WrappersManagerImpl.IsPatched(517))
			{
				WrappersManagerImpl.GetPatch(517).__Gen_Wrap_217(ref this);
				return;
			}
			if (m_Edges.IsCreated)
			{
				m_Edges.Dispose();
			}
			if (m_Stars.IsCreated)
			{
				m_Stars.Dispose();
			}
			if (m_SPArray.IsCreated)
			{
				m_SPArray.Dispose();
			}
			if (m_Cells.IsCreated)
			{
				m_Cells.Dispose();
			}
			if (m_ILArray.IsCreated)
			{
				m_ILArray.Dispose();
			}
			if (m_IUArray.IsCreated)
			{
				m_IUArray.Dispose();
			}
			if (m_Flags.IsCreated)
			{
				m_Flags.Dispose();
			}
			if (m_Neighbors.IsCreated)
			{
				m_Neighbors.Dispose();
			}
			if (m_Constraints.IsCreated)
			{
				m_Constraints.Dispose();
			}
		}
	}
}
