namespace Spine
{
	public class SkeletonClipping
	{
		internal Triangulator triangulator;

		internal readonly ExposedList<float> clippingPolygon = new ExposedList<float>(0);

		internal readonly ExposedList<ExposedList<float>> clippingPolygons = new ExposedList<ExposedList<float>>(1);

		internal readonly ExposedList<float> clipOutput = new ExposedList<float>(0);

		internal readonly ExposedList<float> clippedVertices = new ExposedList<float>(0);

		internal readonly ExposedList<float> clippedUVs = new ExposedList<float>(0);

		internal readonly ExposedList<int> clippedTriangles = new ExposedList<int>(0);

		internal readonly ExposedList<float> inverseVertices = new ExposedList<float>(0);

		internal readonly ExposedList<float> scratch = new ExposedList<float>(0);

		internal ClippingAttachment clipAttachment;

		private bool inverse;

		public ExposedList<float> ClippedVertices => clippedVertices;

		public ExposedList<int> ClippedTriangles => clippedTriangles;

		public ExposedList<float> ClippedUVs => clippedUVs;

		public bool IsClipping => clipAttachment != null;

		public int ClipStart(Skeleton skeleton, Slot slot, ClippingAttachment clip)
		{
			if (clipAttachment != null)
			{
				return 0;
			}
			clipAttachment = clip;
			int worldVerticesLength = clip.worldVerticesLength;
			inverse = clip.Inverse;
			clip.ComputeWorldVertices(skeleton, slot, 0, worldVerticesLength, clippingPolygon.EnsureSize(worldVerticesLength).Items, 0);
			bool flag = MakeClockwise(clippingPolygon);
			if (flag || inverse || clip.Convex)
			{
				if (!flag)
				{
					MakeConvex(clippingPolygon);
				}
				clippingPolygon.Add(clippingPolygon.Items[0]);
				clippingPolygon.Add(clippingPolygon.Items[1]);
				clippingPolygons.Add(clippingPolygon);
			}
			else
			{
				if (triangulator == null)
				{
					triangulator = new Triangulator();
				}
				clippingPolygons.AddRange(triangulator.Decompose(clippingPolygon, triangulator.Triangulate(clippingPolygon)));
			}
			return clippingPolygons.Count;
		}

		public void ClipEnd(Slot slot)
		{
			if (clipAttachment != null && clipAttachment.endSlot == slot.data)
			{
				ClipEnd();
			}
		}

		public void ClipEnd()
		{
			if (clipAttachment != null)
			{
				clipAttachment = null;
				clippingPolygons.Clear();
			}
		}

		public bool ClipTriangles(float[] vertices, int[] triangles, int trianglesLength)
		{
			ExposedList<float> exposedList = clippedVertices;
			exposedList.Count = 0;
			ExposedList<int> exposedList2 = clippedTriangles;
			exposedList2.Count = 0;
			int num = 0;
			if (inverse)
			{
				ExposedList<float> polygon = clippingPolygons.Items[0];
				for (int i = 0; i < trianglesLength; i += 3)
				{
					int num2 = triangles[i] << 1;
					float x = vertices[num2];
					float y = vertices[num2 + 1];
					num2 = triangles[i + 1] << 1;
					float x2 = vertices[num2];
					float y2 = vertices[num2 + 1];
					num2 = triangles[i + 2] << 1;
					float x3 = vertices[num2];
					float y3 = vertices[num2 + 1];
					ClipInverse(x, y, x2, y2, x3, y3, polygon);
					float[] items = inverseVertices.Items;
					int j = 0;
					int num3;
					for (int count = inverseVertices.Count; j < count; j += num3)
					{
						num3 = (int)items[j++];
						int num4 = num3 >> 1;
						int count2 = exposedList.Count;
						float[] items2 = exposedList.EnsureSize(count2 + num3).Items;
						Array.Copy(items, j, items2, count2, num3);
						count2 = exposedList2.Count;
						int[] items3 = exposedList2.EnsureSize(count2 + 3 * (num4 - 2)).Items;
						int num5 = 1;
						while (num5 < num4 - 1)
						{
							items3[count2] = num;
							items3[count2 + 1] = num + num5;
							items3[count2 + 2] = num + num5 + 1;
							num5++;
							count2 += 3;
						}
						num += num4;
					}
				}
				return true;
			}
			ExposedList<float> exposedList3 = clipOutput;
			ExposedList<float>[] items4 = clippingPolygons.Items;
			int count3 = clippingPolygons.Count;
			float[] array = null;
			for (int k = 0; k < trianglesLength; k += 3)
			{
				int num6 = triangles[k] << 1;
				float num7 = vertices[num6];
				float num8 = vertices[num6 + 1];
				num6 = triangles[k + 1] << 1;
				float num9 = vertices[num6];
				float num10 = vertices[num6 + 1];
				num6 = triangles[k + 2] << 1;
				float num11 = vertices[num6];
				float num12 = vertices[num6 + 1];
				for (int l = 0; l < count3; l++)
				{
					int count4 = exposedList.Count;
					if (Clip(num7, num8, num9, num10, num11, num12, items4[l]))
					{
						array = exposedList3.Items;
						int count5 = exposedList3.Count;
						if (count5 != 0)
						{
							int num13 = count5 >> 1;
							float[] items5 = exposedList.EnsureSize(count4 + count5).Items;
							Array.Copy(array, 0, items5, count4, count5);
							count4 = exposedList2.Count;
							int[] items6 = exposedList2.EnsureSize(count4 + 3 * (num13 - 2)).Items;
							int num14 = 1;
							int num15 = num13 - 1;
							while (num14 < num15)
							{
								items6[count4] = num;
								items6[count4 + 1] = num + num14;
								items6[count4 + 2] = num + num14 + 1;
								num14++;
								count4 += 3;
							}
							num += num13;
						}
						continue;
					}
					float[] items7 = exposedList.EnsureSize(count4 + 6).Items;
					items7[count4] = num7;
					items7[count4 + 1] = num8;
					items7[count4 + 2] = num9;
					items7[count4 + 3] = num10;
					items7[count4 + 4] = num11;
					items7[count4 + 5] = num12;
					count4 = exposedList2.Count;
					int[] items8 = exposedList2.EnsureSize(count4 + 3).Items;
					items8[count4] = num;
					items8[count4 + 1] = num + 1;
					items8[count4 + 2] = num + 2;
					num += 3;
					break;
				}
			}
			return array != null;
		}

		public bool ClipTriangles(float[] vertices, int[] triangles, int trianglesLength, float[] uvs)
		{
			ExposedList<float> exposedList = clippedVertices;
			exposedList.Count = 0;
			ExposedList<int> exposedList2 = clippedTriangles;
			exposedList2.Count = 0;
			ExposedList<float> exposedList3 = clippedUVs;
			exposedList3.Count = 0;
			int num = 0;
			if (inverse)
			{
				ExposedList<float> polygon = clippingPolygons.Items[0];
				for (int i = 0; i < trianglesLength; i += 3)
				{
					int num2 = triangles[i] << 1;
					int num3 = triangles[i + 1] << 1;
					int num4 = triangles[i + 2] << 1;
					float num5 = vertices[num2];
					float num6 = vertices[num2 + 1];
					float num7 = vertices[num3];
					float num8 = vertices[num3 + 1];
					float num9 = vertices[num4];
					float num10 = vertices[num4 + 1];
					ClipInverse(num5, num6, num7, num8, num9, num10, polygon);
					int count = inverseVertices.Count;
					if (count == 0)
					{
						continue;
					}
					float num11 = uvs[num2];
					float num12 = uvs[num2 + 1];
					float num13 = uvs[num3];
					float num14 = uvs[num3 + 1];
					float num15 = uvs[num4];
					float num16 = uvs[num4 + 1];
					float num17 = num8 - num10;
					float num18 = num9 - num7;
					float num19 = num5 - num9;
					float num20 = num10 - num6;
					float num21 = 1f / (num17 * num19 + num18 * (num6 - num10));
					float[] items = inverseVertices.Items;
					int num22;
					for (int j = 0; j < count; j += num22)
					{
						num22 = (int)items[j++];
						int num23 = num22 >> 1;
						int num24 = exposedList.Count;
						float[] items2 = exposedList.EnsureSize(num24 + num22).Items;
						float[] items3 = exposedList3.EnsureSize(num24 + num22).Items;
						int num25 = 0;
						while (num25 < num22)
						{
							float num26 = items[j + num25];
							float num27 = items[j + num25 + 1];
							items2[num24] = num26;
							items2[num24 + 1] = num27;
							float num28 = num26 - num9;
							float num29 = num27 - num10;
							float num30 = (num17 * num28 + num18 * num29) * num21;
							float num31 = (num20 * num28 + num19 * num29) * num21;
							float num32 = 1f - num30 - num31;
							items3[num24] = num11 * num30 + num13 * num31 + num15 * num32;
							items3[num24 + 1] = num12 * num30 + num14 * num31 + num16 * num32;
							num25 += 2;
							num24 += 2;
						}
						num24 = exposedList2.Count;
						int[] items4 = exposedList2.EnsureSize(num24 + 3 * (num23 - 2)).Items;
						int num33 = 1;
						while (num33 < num23 - 1)
						{
							items4[num24] = num;
							items4[num24 + 1] = num + num33;
							items4[num24 + 2] = num + num33 + 1;
							num33++;
							num24 += 3;
						}
						num += num23;
					}
				}
				return true;
			}
			ExposedList<float> exposedList4 = clipOutput;
			ExposedList<float>[] items5 = clippingPolygons.Items;
			int count2 = clippingPolygons.Count;
			float[] array = null;
			for (int k = 0; k < trianglesLength; k += 3)
			{
				int num34 = triangles[k] << 1;
				float num35 = vertices[num34];
				float num36 = vertices[num34 + 1];
				float num37 = uvs[num34];
				float num38 = uvs[num34 + 1];
				num34 = triangles[k + 1] << 1;
				float num39 = vertices[num34];
				float num40 = vertices[num34 + 1];
				float num41 = uvs[num34];
				float num42 = uvs[num34 + 1];
				num34 = triangles[k + 2] << 1;
				float num43 = vertices[num34];
				float num44 = vertices[num34 + 1];
				float num45 = uvs[num34];
				float num46 = uvs[num34 + 1];
				float num47 = 0f;
				float num48 = 0f;
				float num49 = 0f;
				float num50 = 0f;
				float num51 = 0f;
				for (int l = 0; l < count2; l++)
				{
					int num52 = exposedList.Count;
					if (Clip(num35, num36, num39, num40, num43, num44, items5[l]))
					{
						array = exposedList4.Items;
						int count3 = exposedList4.Count;
						if (count3 != 0)
						{
							int num53 = count3 >> 1;
							if (num51 == 0f)
							{
								num47 = num40 - num44;
								num48 = num43 - num39;
								num49 = num35 - num43;
								num50 = num44 - num36;
								num51 = 1f / (num47 * num49 - num48 * num50);
							}
							float[] items6 = exposedList.EnsureSize(num52 + num53 * 2).Items;
							float[] items7 = exposedList3.EnsureSize(num52 + num53 * 2).Items;
							int num54 = 0;
							while (num54 < count3)
							{
								float num55 = array[num54];
								float num56 = array[num54 + 1];
								items6[num52] = num55;
								items6[num52 + 1] = num56;
								float num57 = num55 - num43;
								float num58 = num56 - num44;
								float num59 = (num47 * num57 + num48 * num58) * num51;
								float num60 = (num50 * num57 + num49 * num58) * num51;
								float num61 = 1f - num59 - num60;
								items7[num52] = num37 * num59 + num41 * num60 + num45 * num61;
								items7[num52 + 1] = num38 * num59 + num42 * num60 + num46 * num61;
								num54 += 2;
								num52 += 2;
							}
							num52 = exposedList2.Count;
							int[] items8 = exposedList2.EnsureSize(num52 + 3 * (num53 - 2)).Items;
							num53--;
							int num62 = 1;
							while (num62 < num53)
							{
								items8[num52] = num;
								items8[num52 + 1] = num + num62;
								items8[num52 + 2] = num + num62 + 1;
								num62++;
								num52 += 3;
							}
							num += num53 + 1;
						}
						continue;
					}
					float[] items9 = exposedList.EnsureSize(num52 + 6).Items;
					items9[num52] = num35;
					items9[num52 + 1] = num36;
					items9[num52 + 2] = num39;
					items9[num52 + 3] = num40;
					items9[num52 + 4] = num43;
					items9[num52 + 5] = num44;
					float[] items10 = exposedList3.EnsureSize(num52 + 6).Items;
					items10[num52] = num37;
					items10[num52 + 1] = num38;
					items10[num52 + 2] = num41;
					items10[num52 + 3] = num42;
					items10[num52 + 4] = num45;
					items10[num52 + 5] = num46;
					num52 = exposedList2.Count;
					int[] items11 = exposedList2.EnsureSize(num52 + 3).Items;
					items11[num52] = num;
					items11[num52 + 1] = num + 1;
					items11[num52 + 2] = num + 2;
					num += 3;
					break;
				}
			}
			return array != null;
		}

		internal bool Clip(float x1, float y1, float x2, float y2, float x3, float y3, ExposedList<float> polygon)
		{
			ExposedList<float> exposedList = clipOutput;
			bool result = false;
			ExposedList<float> exposedList2;
			ExposedList<float> exposedList3;
			if (polygon.Count % 4 >= 2)
			{
				exposedList2 = clipOutput;
				exposedList3 = scratch;
			}
			else
			{
				exposedList2 = scratch;
				exposedList3 = clipOutput;
			}
			float[] items = polygon.Items;
			float[] items2 = exposedList2.EnsureSize(8).Items;
			items2[0] = x1;
			items2[1] = y1;
			items2[2] = x2;
			items2[3] = y2;
			items2[4] = x3;
			items2[5] = y3;
			items2[6] = x1;
			items2[7] = y1;
			exposedList3.Count = 0;
			int num = polygon.Count - 4;
			int num2 = 0;
			while (true)
			{
				float num3 = items[num2];
				float num4 = items[num2 + 1];
				float num5 = num3 - items[num2 + 2];
				float num6 = num4 - items[num2 + 3];
				int count = exposedList3.Count;
				items2 = exposedList2.Items;
				x1 = items2[0];
				y1 = items2[1];
				float num7 = num6 * (num3 - x1) - num5 * (num4 - y1);
				int i = 2;
				for (int num8 = exposedList2.Count - 2; i <= num8; i += 2)
				{
					x2 = items2[i];
					y2 = items2[i + 1];
					float num9 = num6 * (num3 - x2) - num5 * (num4 - y2);
					if (num7 > 0f)
					{
						if (num9 > 0f)
						{
							exposedList3.Add(x2);
							exposedList3.Add(y2);
						}
						else
						{
							float num10 = x2 - x1;
							float num11 = y2 - y1;
							float num12 = num7 / (num10 * num6 - num11 * num5);
							if (num12 >= 0f && num12 <= 1f)
							{
								exposedList3.Add(x1 + num10 * num12);
								exposedList3.Add(y1 + num11 * num12);
								result = true;
							}
							else
							{
								exposedList3.Add(x2);
								exposedList3.Add(y2);
							}
						}
					}
					else if (num9 > 0f)
					{
						float num13 = x2 - x1;
						float num14 = y2 - y1;
						float num15 = num7 / (num13 * num6 - num14 * num5);
						if (num15 >= 0f && num15 <= 1f)
						{
							exposedList3.Add(x1 + num13 * num15);
							exposedList3.Add(y1 + num14 * num15);
							exposedList3.Add(x2);
							exposedList3.Add(y2);
							result = true;
						}
						else
						{
							exposedList3.Add(x2);
							exposedList3.Add(y2);
						}
					}
					else
					{
						result = true;
					}
					x1 = x2;
					y1 = y2;
					num7 = num9;
				}
				if (count == exposedList3.Count)
				{
					exposedList.Count = 0;
					return true;
				}
				exposedList3.Add(exposedList3.Items[0]);
				exposedList3.Add(exposedList3.Items[1]);
				if (num2 == num)
				{
					break;
				}
				ExposedList<float> exposedList4 = exposedList3;
				exposedList3 = exposedList2;
				exposedList3.Count = 0;
				exposedList2 = exposedList4;
				num2 += 2;
			}
			if (exposedList != exposedList3)
			{
				int num16 = exposedList3.Count - 2;
				exposedList.EnsureSize(num16);
				Array.Copy(exposedList3.Items, 0, exposedList.Items, 0, num16);
			}
			else
			{
				exposedList.EnsureSize(exposedList.Count - 2);
			}
			return result;
		}

		internal void ClipInverse(float x1, float y1, float x2, float y2, float x3, float y3, ExposedList<float> polygon)
		{
			inverseVertices.Count = 0;
			inverseVertices.EnsureCapacity(polygon.Count * 3);
			int num = polygon.Count - 4;
			ExposedList<float> exposedList;
			ExposedList<float> exposedList2;
			if (polygon.Count % 4 >= 2)
			{
				exposedList = clipOutput;
				exposedList2 = scratch;
			}
			else
			{
				exposedList = scratch;
				exposedList2 = clipOutput;
			}
			float[] items = polygon.Items;
			float[] items2 = exposedList.EnsureSize(8).Items;
			items2[0] = x1;
			items2[1] = y1;
			items2[2] = x2;
			items2[3] = y2;
			items2[4] = x3;
			items2[5] = y3;
			items2[6] = x1;
			items2[7] = y1;
			exposedList2.Count = 0;
			int num2 = 0;
			while (true)
			{
				float num3 = items[num2];
				float num4 = items[num2 + 1];
				float num5 = num3 - items[num2 + 2];
				float num6 = num4 - items[num2 + 3];
				int count = exposedList2.Count;
				int num7 = inverseVertices.Count++;
				items2 = exposedList.Items;
				x1 = items2[0];
				y1 = items2[1];
				float num8 = num6 * (num3 - x1) - num5 * (num4 - y1);
				int i = 2;
				for (int num9 = exposedList.Count - 2; i <= num9; i += 2)
				{
					x2 = items2[i];
					y2 = items2[i + 1];
					float num10 = num6 * (num3 - x2) - num5 * (num4 - y2);
					if (num8 > 0f)
					{
						if (num10 > 0f)
						{
							exposedList2.Add(x2);
							exposedList2.Add(y2);
						}
						else
						{
							float num11 = x2 - x1;
							float num12 = y2 - y1;
							float num13 = num8 / (num11 * num6 - num12 * num5);
							if (num13 >= 0f && num13 <= 1f)
							{
								float item = x1 + num11 * num13;
								float item2 = y1 + num12 * num13;
								exposedList2.Add(item);
								exposedList2.Add(item2);
								inverseVertices.Add(item);
								inverseVertices.Add(item2);
								inverseVertices.Add(x2);
								inverseVertices.Add(y2);
							}
							else
							{
								exposedList2.Add(x2);
								exposedList2.Add(y2);
							}
						}
					}
					else if (num10 > 0f)
					{
						float num14 = x2 - x1;
						float num15 = y2 - y1;
						float num16 = num8 / (num14 * num6 - num15 * num5);
						if (num16 >= 0f && num16 <= 1f)
						{
							float item3 = x1 + num14 * num16;
							float item4 = y1 + num15 * num16;
							inverseVertices.Add(item3);
							inverseVertices.Add(item4);
							exposedList2.Add(item3);
							exposedList2.Add(item4);
							exposedList2.Add(x2);
							exposedList2.Add(y2);
						}
						else
						{
							exposedList2.Add(x2);
							exposedList2.Add(y2);
						}
					}
					else
					{
						inverseVertices.Add(x2);
						inverseVertices.Add(y2);
					}
					x1 = x2;
					y1 = y2;
					num8 = num10;
				}
				int num17 = inverseVertices.Count - num7 - 1;
				if (num17 >= 6)
				{
					inverseVertices.Items[num7] = num17;
				}
				else
				{
					inverseVertices.Count = num7;
				}
				if (count != exposedList2.Count)
				{
					exposedList2.Add(exposedList2.Items[0]);
					exposedList2.Add(exposedList2.Items[1]);
					if (num2 != num)
					{
						ExposedList<float> exposedList3 = exposedList2;
						exposedList2 = exposedList;
						exposedList2.Count = 0;
						exposedList = exposedList3;
						num2 += 2;
						continue;
					}
					break;
				}
				break;
			}
		}

		public static bool MakeClockwise(ExposedList<float> polygon)
		{
			float[] items = polygon.Items;
			int count = polygon.Count;
			bool flag = true;
			bool flag2 = true;
			float num = 0f;
			float num2 = items[count - 2];
			float num3 = items[count - 1];
			float num4 = items[0];
			float num5 = items[1];
			for (int i = 2; i < count; i += 2)
			{
				float num6 = items[i];
				float num7 = items[i + 1];
				num += num4 * num7 - num6 * num5;
				float num8 = (num4 - num2) * (num7 - num5) - (num5 - num3) * (num6 - num4);
				flag2 &= num8 <= 0f;
				flag &= num8 >= 0f;
				num2 = num4;
				num3 = num5;
				num4 = num6;
				num5 = num7;
			}
			num += num4 * items[1] - items[0] * num5;
			float num9 = (num4 - num2) * (items[1] - num5) - (num5 - num3) * (items[0] - num4);
			flag2 &= num9 <= 0f;
			flag &= num9 >= 0f;
			if (num >= 0f)
			{
				int j = 0;
				int num10 = count - 2;
				for (int num11 = count >> 1; j < num11; j += 2)
				{
					float num12 = items[j];
					float num13 = items[j + 1];
					int num14 = num10 - j;
					items[j] = items[num14];
					items[j + 1] = items[num14 + 1];
					items[num14] = num12;
					items[num14 + 1] = num13;
				}
				return flag;
			}
			return flag2;
		}

		private void MakeConvex(ExposedList<float> polygon)
		{
			int count = polygon.Count;
			polygon.EnsureCapacity(count);
			float[] items = polygon.Items;
			float[] items2 = clipOutput.EnsureSize(count).Items;
			items2[0] = items[0];
			items2[1] = items[1];
			for (int i = 2; i < count; i += 2)
			{
				float num = items[i];
				float num2 = items[i + 1];
				int num3 = i - 2;
				while (num3 >= 0 && (items2[num3] > num || (items2[num3] == num && items2[num3 + 1] > num2)))
				{
					items2[num3 + 2] = items2[num3];
					items2[num3 + 3] = items2[num3 + 1];
					num3 -= 2;
				}
				items2[num3 + 2] = num;
				items2[num3 + 3] = num2;
			}
			items[0] = items2[0];
			items[1] = items2[1];
			items[2] = items2[2];
			items[3] = items2[3];
			int num4 = 4;
			int num5 = 4;
			while (num5 < count)
			{
				float num6 = items2[num5];
				float num7 = items2[num5 + 1];
				while ((items[num4 - 2] - items[num4 - 4]) * (num7 - items[num4 - 3]) - (items[num4 - 1] - items[num4 - 3]) * (num6 - items[num4 - 4]) >= 0f)
				{
					num4 -= 2;
					if (num4 == 2)
					{
						break;
					}
				}
				items[num4] = num6;
				items[num4 + 1] = num7;
				num5 += 2;
				num4 += 2;
			}
			items[num4] = items2[count - 4];
			items[num4 + 1] = items2[count - 3];
			int num8 = num4;
			num4 += 2;
			int num9 = count - 6;
			while (num9 >= 0)
			{
				float num10 = items2[num9];
				float num11 = items2[num9 + 1];
				while ((items[num4 - 2] - items[num4 - 4]) * (num11 - items[num4 - 3]) - (items[num4 - 1] - items[num4 - 3]) * (num10 - items[num4 - 4]) >= 0f)
				{
					num4 -= 2;
					if (num4 == num8)
					{
						break;
					}
				}
				items[num4] = num10;
				items[num4 + 1] = num11;
				num9 -= 2;
				num4 += 2;
			}
			polygon.Count = num4 - 2;
		}
	}
}
