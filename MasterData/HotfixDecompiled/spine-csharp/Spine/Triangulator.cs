namespace Spine
{
	public class Triangulator
	{
		private readonly ExposedList<ExposedList<float>> convexPolygons = new ExposedList<ExposedList<float>>();

		private readonly ExposedList<ExposedList<int>> convexPolygonsIndices = new ExposedList<ExposedList<int>>();

		private readonly ExposedList<int> indicesArray = new ExposedList<int>();

		private readonly ExposedList<bool> isConcaveArray = new ExposedList<bool>();

		private readonly ExposedList<int> triangles = new ExposedList<int>();

		private readonly Pool<ExposedList<float>> polygonPool = new Pool<ExposedList<float>>();

		private readonly Pool<ExposedList<int>> polygonIndicesPool = new Pool<ExposedList<int>>();

		public ExposedList<int> Triangulate(ExposedList<float> verticesArray)
		{
			float[] items = verticesArray.Items;
			int num = verticesArray.Count >> 1;
			ExposedList<int> exposedList = indicesArray;
			exposedList.Clear();
			int[] items2 = exposedList.EnsureSize(num).Items;
			for (int i = 0; i < num; i++)
			{
				items2[i] = i;
			}
			ExposedList<bool> exposedList2 = isConcaveArray;
			bool[] items3 = exposedList2.EnsureSize(num).Items;
			for (int j = 0; j < num; j++)
			{
				items3[j] = IsConcave(j, num, items, items2);
			}
			ExposedList<int> exposedList3 = triangles;
			exposedList3.Clear();
			exposedList3.EnsureCapacity(Math.Max(0, num - 2) * 3);
			while (num > 3)
			{
				int num2 = num - 1;
				int num3 = 0;
				int num4 = 1;
				while (true)
				{
					if (!items3[num3])
					{
						int num5 = items2[num2] << 1;
						int num6 = items2[num3] << 1;
						int num7 = items2[num4] << 1;
						float num8 = items[num5];
						float num9 = items[num5 + 1];
						float num10 = items[num6];
						float num11 = items[num6 + 1];
						float num12 = items[num7];
						float num13 = items[num7 + 1];
						int num14 = ((num4 + 1 < num) ? (num4 + 1) : 0);
						while (num14 != num2)
						{
							if (items3[num14])
							{
								int num15 = items2[num14] << 1;
								float p3x = items[num15];
								float p3y = items[num15 + 1];
								if (PositiveArea(num12, num13, num8, num9, p3x, p3y) && PositiveArea(num8, num9, num10, num11, p3x, p3y) && PositiveArea(num10, num11, num12, num13, p3x, p3y))
								{
									goto IL_0172;
								}
							}
							if (++num14 == num)
							{
								num14 = 0;
							}
						}
						break;
					}
					goto IL_0172;
					IL_0172:
					if (num4 == 0)
					{
						while (items3[num3])
						{
							num3--;
							if (num3 <= 0)
							{
								break;
							}
						}
						num2 = ((num3 > 0) ? (num3 - 1) : (num - 1));
						num4 = ((num3 + 1 < num) ? (num3 + 1) : 0);
						break;
					}
					num2 = num3;
					num3 = num4;
					if (++num4 == num)
					{
						num4 = 0;
					}
				}
				exposedList3.Add(items2[num2]);
				exposedList3.Add(items2[num3]);
				exposedList3.Add(items2[num4]);
				exposedList.RemoveAt(num3);
				exposedList2.RemoveAt(num3);
				num--;
				int num16 = ((num3 > 0) ? (num3 - 1) : (num - 1));
				int num17 = ((num3 < num) ? num3 : 0);
				items3[num16] = IsConcave(num16, num, items, items2);
				items3[num17] = IsConcave(num17, num, items, items2);
			}
			if (num == 3)
			{
				exposedList3.Add(items2[2]);
				exposedList3.Add(items2[0]);
				exposedList3.Add(items2[1]);
			}
			return exposedList3;
		}

		public ExposedList<ExposedList<float>> Decompose(ExposedList<float> verticesArray, ExposedList<int> triangles)
		{
			float[] items = verticesArray.Items;
			ExposedList<ExposedList<float>> exposedList = convexPolygons;
			int i = 0;
			for (int count = exposedList.Count; i < count; i++)
			{
				polygonPool.Free(exposedList.Items[i]);
			}
			exposedList.Clear();
			ExposedList<ExposedList<int>> exposedList2 = convexPolygonsIndices;
			int j = 0;
			for (int count2 = exposedList2.Count; j < count2; j++)
			{
				polygonIndicesPool.Free(exposedList2.Items[j]);
			}
			exposedList2.Clear();
			ExposedList<int> exposedList3 = polygonIndicesPool.Obtain();
			exposedList3.Clear();
			ExposedList<float> exposedList4 = polygonPool.Obtain();
			exposedList4.Clear();
			int num = -1;
			int num2 = 0;
			int[] items2 = triangles.Items;
			int k = 0;
			for (int count3 = triangles.Count; k < count3; k += 3)
			{
				int num3 = items2[k] << 1;
				int num4 = items2[k + 1] << 1;
				int num5 = items2[k + 2] << 1;
				float num6 = items[num3];
				float num7 = items[num3 + 1];
				float num8 = items[num4];
				float num9 = items[num4 + 1];
				float num10 = items[num5];
				float num11 = items[num5 + 1];
				if (num == num3)
				{
					int num12 = exposedList4.Count - 4;
					float[] items3 = exposedList4.Items;
					if (Winding(items3[num12], items3[num12 + 1], items3[num12 + 2], items3[num12 + 3], num10, num11) == num2 && Winding(num10, num11, items3[0], items3[1], items3[2], items3[3]) == num2)
					{
						exposedList4.Add(num10);
						exposedList4.Add(num11);
						exposedList3.Add(num5);
						continue;
					}
				}
				if (exposedList4.Count > 0)
				{
					exposedList.Add(exposedList4);
					exposedList2.Add(exposedList3);
					exposedList4 = polygonPool.Obtain();
					exposedList3 = polygonIndicesPool.Obtain();
				}
				exposedList4.Clear();
				exposedList4.Add(num6);
				exposedList4.Add(num7);
				exposedList4.Add(num8);
				exposedList4.Add(num9);
				exposedList4.Add(num10);
				exposedList4.Add(num11);
				exposedList3.Clear();
				exposedList3.Add(num3);
				exposedList3.Add(num4);
				exposedList3.Add(num5);
				num2 = Winding(num6, num7, num8, num9, num10, num11);
				num = num3;
			}
			if (exposedList4.Count > 0)
			{
				exposedList.Add(exposedList4);
				exposedList2.Add(exposedList3);
			}
			int l = 0;
			for (int count4 = exposedList.Count; l < count4; l++)
			{
				exposedList3 = exposedList2.Items[l];
				if (exposedList3.Count == 0)
				{
					continue;
				}
				int num13 = exposedList3.Items[0];
				int num14 = exposedList3.Items[exposedList3.Count - 1];
				exposedList4 = exposedList.Items[l];
				int num15 = exposedList4.Count - 4;
				float[] items4 = exposedList4.Items;
				float p1x = items4[num15];
				float p1y = items4[num15 + 1];
				float num16 = items4[num15 + 2];
				float num17 = items4[num15 + 3];
				float num18 = items4[0];
				float num19 = items4[1];
				float p3x = items4[2];
				float p3y = items4[3];
				int num20 = Winding(p1x, p1y, num16, num17, num18, num19);
				for (int m = 0; m < count4; m++)
				{
					if (m == l)
					{
						continue;
					}
					ExposedList<int> exposedList5 = exposedList2.Items[m];
					if (exposedList5.Count == 3)
					{
						int num21 = exposedList5.Items[0];
						int num22 = exposedList5.Items[1];
						int num23 = exposedList5.Items[2];
						ExposedList<float> exposedList6 = exposedList.Items[m];
						float num24 = exposedList6.Items[exposedList6.Count - 2];
						float num25 = exposedList6.Items[exposedList6.Count - 1];
						if (num21 == num13 && num22 == num14 && Winding(p1x, p1y, num16, num17, num24, num25) == num20 && Winding(num24, num25, num18, num19, p3x, p3y) == num20)
						{
							exposedList6.Clear();
							exposedList5.Clear();
							exposedList4.Add(num24);
							exposedList4.Add(num25);
							exposedList3.Add(num23);
							num14 = num23;
							p1x = num16;
							p1y = num17;
							num16 = num24;
							num17 = num25;
							m = -1;
						}
					}
				}
			}
			for (int num26 = exposedList.Count - 1; num26 >= 0; num26--)
			{
				exposedList4 = exposedList.Items[num26];
				if (exposedList4.Count == 0)
				{
					exposedList.RemoveAt(num26);
					polygonPool.Free(exposedList4);
					exposedList3 = exposedList2.Items[num26];
					exposedList2.RemoveAt(num26);
					polygonIndicesPool.Free(exposedList3);
				}
				else
				{
					exposedList4.Add(exposedList4.Items[0]);
					exposedList4.Add(exposedList4.Items[1]);
				}
			}
			return exposedList;
		}

		private static bool IsConcave(int index, int vertexCount, float[] vertices, int[] indices)
		{
			int num = indices[(index > 0) ? (index - 1) : (vertexCount - 1)] << 1;
			int num2 = indices[index] << 1;
			int num3 = indices[(index + 1 < vertexCount) ? (index + 1) : 0] << 1;
			return !PositiveArea(vertices[num], vertices[num + 1], vertices[num2], vertices[num2 + 1], vertices[num3], vertices[num3 + 1]);
		}

		private static bool PositiveArea(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y)
		{
			return p1x * (p3y - p2y) + p2x * (p1y - p3y) + p3x * (p2y - p1y) >= 0f;
		}

		private static int Winding(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y)
		{
			if (!(p1x * (p3y - p2y) + p2x * (p1y - p3y) + p3x * (p2y - p1y) >= 0f))
			{
				return -1;
			}
			return 1;
		}
	}
}
