namespace VGame.RenderCore
{
	[BurstCompile]
	internal struct SoftwareOcclusionJob : IJob
	{
		internal const byte OccludeeQueryEvent = 0;

		internal const byte OccluderEvent = 1;

		[Unity.Collections.ReadOnly]
		public NativeArray<float3> Vertices;

		[Unity.Collections.ReadOnly]
		public NativeArray<int> Indices;

		[Unity.Collections.ReadOnly]
		public NativeArray<SoftwareOcclusionJobOccluder> Occluders;

		[Unity.Collections.ReadOnly]
		public NativeArray<byte> SelectedOccluders;

		[Unity.Collections.ReadOnly]
		public NativeArray<SoftwareOcclusionOccludeeBounds> Occludees;

		public NativeArray<byte> FrustumVisibility;

		public NativeArray<int> FrustumCandidateIndices;

		public NativeArray<int> FrustumCandidateCount;

		public NativeArray<SoftwareOcclusionOccludeeQueryShape> OccludeeQueryShapes;

		public NativeArray<SoftwareOcclusionEvent> Events;

		public NativeArray<int> BinEventCounts;

		public NativeArray<ulong> Coverage;

		public NativeArray<byte> Visibility;

		public float3 CameraPosition;

		public float3x4 FrustumPlaneNormals;

		public float4x4 RootLocalToView;

		public float4x4 Projection;

		public float4x4 WorldToView;

		public float4x4 WorldToClip;

		public float NearClip;

		public int EventsPerBin;

		public int OccludeeBoundsExpandPixels;

		public SoftwareOcclusionOccludeeQueryMode OccludeeQueryMode;

		public void Execute()
		{
			SoftwareOcclusionRasterizer.Clear(Coverage);
			for (int i = 0; i < BinEventCounts.Length; i++)
			{
				BinEventCounts[i] = 0;
			}
			for (int j = 0; j < Visibility.Length; j++)
			{
				Visibility[j] = 1;
			}
			int frustumCandidateCount = BuildFrustumCandidates();
			AddOccluderEvents();
			int num = 0;
			for (int k = 0; k < 6; k++)
			{
				if (BinEventCounts[k] > 0)
				{
					num |= 1 << k;
				}
			}
			if (num != 0)
			{
				AddOccludeeEvents(frustumCandidateCount, num);
				for (int l = 0; l < 6; l++)
				{
					int count = BinEventCounts[l];
					int start = l * EventsPerBin;
					HeapSort(start, count);
				}
				for (int m = 0; m < 6; m++)
				{
					int count2 = BinEventCounts[m];
					int start2 = m * EventsPerBin;
					ProcessBin(m, start2, count2);
				}
			}
		}

		private int BuildFrustumCandidates()
		{
			float3x4 float3x5 = 0f;
			float4 x = 0f;
			for (int i = 0; i < 4; i++)
			{
				float3 x2 = FrustumPlaneNormals[i];
				float3x5[i] = math.sign(x2);
				x[i] = math.dot(x2, CameraPosition);
			}
			int num = 0;
			for (int j = 0; j < Occludees.Length; j++)
			{
				SoftwareOcclusionOccludeeBounds softwareOcclusionOccludeeBounds = Occludees[j];
				float4 y = 0f;
				for (int k = 0; k < 4; k++)
				{
					float3 x3 = softwareOcclusionOccludeeBounds.Center - softwareOcclusionOccludeeBounds.Extents * float3x5[k];
					y[k] = math.dot(x3, FrustumPlaneNormals[k]);
				}
				bool flag = math.all(math.step(y, x));
				FrustumVisibility[j] = (byte)(flag ? 1 : 0);
				if (flag)
				{
					FrustumCandidateIndices[num++] = j;
				}
			}
			FrustumCandidateCount[0] = num;
			return num;
		}

		private void AddOccluderEvents()
		{
			for (int i = 0; i < Occluders.Length; i++)
			{
				if (SelectedOccluders[i] == 0)
				{
					continue;
				}
				SoftwareOcclusionJobOccluder softwareOcclusionJobOccluder = Occluders[i];
				int num = softwareOcclusionJobOccluder.IndexOffset + softwareOcclusionJobOccluder.IndexCount;
				for (int j = softwareOcclusionJobOccluder.IndexOffset; j + 2 < num; j += 3)
				{
					int num2 = Indices[j];
					int num3 = Indices[j + 1];
					int num4 = Indices[j + 2];
					if ((uint)num2 < Vertices.Length && (uint)num3 < Vertices.Length && (uint)num4 < Vertices.Length)
					{
						float3 xyz = math.mul(RootLocalToView, new float4(Vertices[num2], 1f)).xyz;
						float3 xyz2 = math.mul(RootLocalToView, new float4(Vertices[num3], 1f)).xyz;
						float3 xyz3 = math.mul(RootLocalToView, new float4(Vertices[num4], 1f)).xyz;
						AddClippedTriangle(xyz, xyz2, xyz3, i);
					}
				}
			}
		}

		private void AddClippedTriangle(float3 v0, float3 v1, float3 v2, int occluderIndex)
		{
			FixedList128Bytes<float3> fixedList128Bytes = new FixedList128Bytes<float3>
			{
				in v0,
				in v1,
				in v2
			};
			FixedList128Bytes<float3> fixedList128Bytes2 = default;
			for (int i = 0; i < fixedList128Bytes.Length; i++)
			{
				float3 item = fixedList128Bytes[i];
				float3 y = fixedList128Bytes[(i + 1) % fixedList128Bytes.Length];
				float num = 0f - item.z - NearClip;
				float num2 = 0f - y.z - NearClip;
				bool flag = num >= 0f;
				bool flag2 = num2 >= 0f;
				if (flag)
				{
					fixedList128Bytes2.Add(in item);
				}
				if (flag != flag2)
				{
					float num3 = num - num2;
					if (math.abs(num3) > 1E-06f)
					{
						float s = math.saturate(num / num3);
						fixedList128Bytes2.Add(math.lerp(item, y, s));
					}
				}
			}
			if (fixedList128Bytes2.Length >= 3)
			{
				for (int j = 2; j < fixedList128Bytes2.Length; j++)
				{
					AddProjectedTriangle(fixedList128Bytes2[0], fixedList128Bytes2[j - 1], fixedList128Bytes2[j], occluderIndex);
				}
			}
		}

		private void AddProjectedTriangle(float3 view0, float3 view1, float3 view2, int occluderIndex)
		{
			float4 float5 = math.mul(Projection, new float4(view0, 1f));
			float4 float6 = math.mul(Projection, new float4(view1, 1f));
			float4 float7 = math.mul(Projection, new float4(view2, 1f));
			if (math.abs(float5.w) < 1E-06f || math.abs(float6.w) < 1E-06f || math.abs(float7.w) < 1E-06f)
			{
				return;
			}
			float2 float8 = float5.xy / float5.w;
			float2 float9 = float6.xy / float6.w;
			float2 float10 = float7.xy / float7.w;
			if (!math.all(math.isfinite(float8)) || !math.all(math.isfinite(float9)) || !math.all(math.isfinite(float10)))
			{
				return;
			}
			float2 float11 = math.min(float8, math.min(float9, float10));
			float2 float12 = math.max(float8, math.max(float9, float10));
			if (!(float12.x <= -1f) && !(float11.x >= 1f) && !(float12.y <= -1f) && !(float11.y >= 1f))
			{
				SoftwareOcclusionEvent item = new SoftwareOcclusionEvent
				{
					Type = 1,
					Depth = math.max(0f - view0.z, math.max(0f - view1.z, 0f - view2.z)),
					P0 = ToScreen(float8),
					P1 = ToScreen(float9),
					P2 = ToScreen(float10),
					SubjectIndex = occluderIndex
				};
				float num = math.min(item.P0.x, math.min(item.P1.x, item.P2.x));
				float num2 = math.max(item.P0.x, math.max(item.P1.x, item.P2.x));
				int num3 = math.clamp((int)math.floor(num / 64f), 0, 5);
				int num4 = math.clamp((int)math.floor(num2 / 64f), 0, 5);
				for (int i = num3; i <= num4; i++)
				{
					AddEvent(i, item);
				}
			}
		}

		private void AddOccludeeEvents(int frustumCandidateCount, int occluderBinMask)
		{
			bool flag = OccludeeQueryMode == SoftwareOcclusionOccludeeQueryMode.ConvexHull;
			float3 x = new float3(WorldToView.c0.z, WorldToView.c1.z, WorldToView.c2.z);
			float3 x2 = math.abs(x);
			float z = WorldToView.c3.z;
			float3 float5 = new float3(WorldToClip.c0.x, WorldToClip.c0.y, WorldToClip.c0.w);
			float3 float6 = new float3(WorldToClip.c1.x, WorldToClip.c1.y, WorldToClip.c1.w);
			float3 float7 = new float3(WorldToClip.c2.x, WorldToClip.c2.y, WorldToClip.c2.w);
			float3 float8 = new float3(WorldToClip.c3.x, WorldToClip.c3.y, WorldToClip.c3.w);
			for (int i = 0; i < frustumCandidateCount; i++)
			{
				int num = FrustumCandidateIndices[i];
				SoftwareOcclusionOccludeeBounds softwareOcclusionOccludeeBounds = Occludees[num];
				float num2 = math.dot(x, softwareOcclusionOccludeeBounds.Center) + z;
				float num3 = math.dot(x2, softwareOcclusionOccludeeBounds.Extents);
				float num4 = 0f - (num2 + num3);
				if (!math.isfinite(num4) || num4 <= NearClip)
				{
					continue;
				}
				float3 float9 = float5 * softwareOcclusionOccludeeBounds.Center.x + float6 * softwareOcclusionOccludeeBounds.Center.y + float7 * softwareOcclusionOccludeeBounds.Center.z + float8;
				float3 float10 = float5 * softwareOcclusionOccludeeBounds.Extents.x;
				float3 float11 = float6 * softwareOcclusionOccludeeBounds.Extents.y;
				float3 float12 = float7 * softwareOcclusionOccludeeBounds.Extents.z;
				float2 float13 = new float2(float.MaxValue);
				float2 float14 = new float2(float.MinValue);
				FixedList128Bytes<float2> screenPoints = default;
				bool flag2 = true;
				for (int j = 0; j < 8; j++)
				{
					float3 float15 = float9 + (((j & 1) == 0) ? (-float10) : float10) + (((j & 2) == 0) ? (-float11) : float11) + (((j & 4) == 0) ? (-float12) : float12);
					float z2 = float15.z;
					if (!math.isfinite(z2) || math.abs(z2) < 1E-06f)
					{
						flag2 = false;
						break;
					}
					float2 float16 = float15.xy / z2;
					if (!math.all(math.isfinite(float16)))
					{
						flag2 = false;
						break;
					}
					float13 = math.min(float13, float16);
					float14 = math.max(float14, float16);
					if (flag)
					{
						screenPoints.Add(ToScreen(float16));
					}
				}
				if (!flag2 || float14.x <= -1f || float13.x >= 1f || float14.y <= -1f || float13.y >= 1f)
				{
					continue;
				}
				float2 float17 = ToScreen(float13);
				float2 float18 = ToScreen(float14);
				int num5 = math.clamp((int)math.floor(float17.x) - OccludeeBoundsExpandPixels, 0, 383);
				int num6 = math.clamp((int)math.floor(float17.y) - OccludeeBoundsExpandPixels, 0, 255);
				int num7 = math.clamp((int)math.ceil(float18.x) + OccludeeBoundsExpandPixels, 0, 383);
				int num8 = math.clamp((int)math.ceil(float18.y) + OccludeeBoundsExpandPixels, 0, 255);
				if (num5 > num7 || num6 > num8)
				{
					continue;
				}
				int num9 = num5 / 64;
				int num10 = num7 / 64;
				int num11 = (1 << num10 - num9 + 1) - 1 << num9;
				if ((occluderBinMask & num11) != num11)
				{
					continue;
				}
				if (flag)
				{
					SoftwareOcclusionOccludeeQueryShape value = BuildConvexHull(screenPoints);
					if (value.ConvexHull.Length < 3)
					{
						continue;
					}
					OccludeeQueryShapes[num] = value;
				}
				SoftwareOcclusionEvent item = new SoftwareOcclusionEvent
				{
					Type = 0,
					Depth = num4,
					SubjectIndex = num,
					MinX = num5,
					MinY = num6,
					MaxX = num7,
					MaxY = num8
				};
				bool flag3 = true;
				for (int k = num9; k <= num10; k++)
				{
					flag3 &= AddEvent(k, item);
				}
				if (flag3)
				{
					Visibility[num] = 0;
				}
			}
		}

		private bool AddEvent(int bin, SoftwareOcclusionEvent item)
		{
			int num = BinEventCounts[bin];
			if (num >= EventsPerBin)
			{
				return false;
			}
			Events[bin * EventsPerBin + num] = item;
			BinEventCounts[bin] = num + 1;
			return true;
		}

		internal void ProcessBin(int bin, int start, int count)
		{
			int num = FindLastPendingQueryOffset(start, count);
			if (num < 0)
			{
				return;
			}
			SoftwareOcclusionBinCoverageState coverageState = default;
			for (int i = 0; i <= num; i++)
			{
				SoftwareOcclusionEvent softwareOcclusionEvent = Events[start + i];
				if (softwareOcclusionEvent.Type == 1)
				{
					if (SoftwareOcclusionRasterizer.RasterizeTriangle(Coverage, bin, softwareOcclusionEvent.P0, softwareOcclusionEvent.P1, softwareOcclusionEvent.P2, ref coverageState))
					{
						break;
					}
				}
				else if (Visibility[softwareOcclusionEvent.SubjectIndex] == 0)
				{
					bool flag;
					if (OccludeeQueryMode == SoftwareOcclusionOccludeeQueryMode.ConvexHull)
					{
						FixedList128Bytes<float2> convexHull = OccludeeQueryShapes[softwareOcclusionEvent.SubjectIndex].ConvexHull;
						flag = SoftwareOcclusionRasterizer.IsConvexHullVisible(Coverage, bin, in convexHull, softwareOcclusionEvent.MinX, softwareOcclusionEvent.MinY, softwareOcclusionEvent.MaxX, softwareOcclusionEvent.MaxY, OccludeeBoundsExpandPixels, in coverageState);
					}
					else
					{
						flag = SoftwareOcclusionRasterizer.IsRectangleVisible(Coverage, bin, softwareOcclusionEvent.MinX, softwareOcclusionEvent.MinY, softwareOcclusionEvent.MaxX, softwareOcclusionEvent.MaxY, in coverageState);
					}
					if (flag)
					{
						Visibility[softwareOcclusionEvent.SubjectIndex] = 1;
					}
				}
			}
		}

		private int FindLastPendingQueryOffset(int start, int count)
		{
			for (int num = count - 1; num >= 0; num--)
			{
				SoftwareOcclusionEvent softwareOcclusionEvent = Events[start + num];
				if (softwareOcclusionEvent.Type == 0 && Visibility[softwareOcclusionEvent.SubjectIndex] == 0)
				{
					return num;
				}
			}
			return -1;
		}

		private static SoftwareOcclusionOccludeeQueryShape BuildConvexHull(FixedList128Bytes<float2> screenPoints)
		{
			for (int i = 1; i < screenPoints.Length; i++)
			{
				float2 float5 = screenPoints[i];
				int num = i - 1;
				while (num >= 0 && ComparePoint(screenPoints[num], float5) > 0)
				{
					screenPoints[num + 1] = screenPoints[num];
					num--;
				}
				screenPoints[num + 1] = float5;
			}
			FixedList128Bytes<float2> fixedList128Bytes = default;
			for (int j = 0; j < screenPoints.Length; j++)
			{
				if (fixedList128Bytes.Length == 0 || math.any(screenPoints[j] != fixedList128Bytes[fixedList128Bytes.Length - 1]))
				{
					fixedList128Bytes.Add(screenPoints[j]);
				}
			}
			SoftwareOcclusionOccludeeQueryShape result = default;
			if (fixedList128Bytes.Length < 3)
			{
				return result;
			}
			FixedList512Bytes<float2> fixedList512Bytes = default;
			for (int k = 0; k < fixedList128Bytes.Length; k++)
			{
				while (fixedList512Bytes.Length >= 2 && ScreenArea(fixedList512Bytes[fixedList512Bytes.Length - 2], fixedList512Bytes[fixedList512Bytes.Length - 1], fixedList128Bytes[k]) <= 0f)
				{
					fixedList512Bytes.RemoveAt(fixedList512Bytes.Length - 1);
				}
				fixedList512Bytes.Add(fixedList128Bytes[k]);
			}
			int length = fixedList512Bytes.Length;
			for (int num2 = fixedList128Bytes.Length - 2; num2 >= 0; num2--)
			{
				while (fixedList512Bytes.Length > length && ScreenArea(fixedList512Bytes[fixedList512Bytes.Length - 2], fixedList512Bytes[fixedList512Bytes.Length - 1], fixedList128Bytes[num2]) <= 0f)
				{
					fixedList512Bytes.RemoveAt(fixedList512Bytes.Length - 1);
				}
				fixedList512Bytes.Add(fixedList128Bytes[num2]);
			}
			if (fixedList512Bytes.Length > 1)
			{
				fixedList512Bytes.RemoveAt(fixedList512Bytes.Length - 1);
			}
			for (int l = 0; l < fixedList512Bytes.Length; l++)
			{
				result.ConvexHull.Add(fixedList512Bytes[l]);
			}
			return result;
		}

		private static int ComparePoint(float2 left, float2 right)
		{
			if (left.x < right.x)
			{
				return -1;
			}
			if (left.x > right.x)
			{
				return 1;
			}
			if (left.y < right.y)
			{
				return -1;
			}
			if (left.y > right.y)
			{
				return 1;
			}
			return 0;
		}

		private void HeapSort(int start, int count)
		{
			for (int num = count / 2 - 1; num >= 0; num--)
			{
				SiftDown(start, count, num);
			}
			for (int num2 = count - 1; num2 > 0; num2--)
			{
				Swap(start, start + num2);
				SiftDown(start, num2, 0);
			}
		}

		private void SiftDown(int start, int count, int root)
		{
			while (true)
			{
				int num = root * 3;
				if (num >= count)
				{
					break;
				}
				int num2 = root;
				if (Compare(Events[start + num], Events[start + num2]) > 0)
				{
					num2 = num;
				}
				if (num + 1 < count && Compare(Events[start + num + 1], Events[start + num2]) > 0)
				{
					num2 = num + 1;
				}
				if (num2 == root)
				{
					break;
				}
				Swap(start + root, start + num2);
				root = num2;
			}
		}

		private static int Compare(SoftwareOcclusionEvent left, SoftwareOcclusionEvent right)
		{
			if (left.Depth < right.Depth)
			{
				return -1;
			}
			if (left.Depth > right.Depth)
			{
				return 1;
			}
			if (left.Type < right.Type)
			{
				return -1;
			}
			if (left.Type > right.Type)
			{
				return 1;
			}
			return left.SubjectIndex.CompareTo(right.SubjectIndex);
		}

		private void Swap(int left, int right)
		{
			SoftwareOcclusionEvent value = Events[left];
			Events[left] = Events[right];
			Events[right] = value;
		}

		private static float ScreenArea(float2 p0, float2 p1, float2 p2)
		{
			float2 float5 = p1 - p0;
			float2 float6 = p2 - p0;
			return float5.x * float6.y - float5.y * float6.x;
		}

		private static float2 ToScreen(float2 ndc)
		{
			return (ndc * 0.5f + 0.5f) * new float2(384f, 256f);
		}
	}
}
