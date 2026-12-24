namespace VGame.RenderCore
{
	internal static class SoftwareOcclusionRasterizer
	{
		public const int Width = 384;

		public const int Height = 256;

		public const int BinWidth = 64;

		public const int BinCount = 6;

		public const int VerticalTileCount = 2;

		public const int VerticalTileHeight = 128;

		public const int CoverageLength = 1536;

		public static void Clear(NativeArray<ulong> coverage)
		{
			for (int i = 0; i < coverage.Length; i++)
			{
				coverage[i] = 0uL;
			}
		}

		public unsafe static void RasterizeTriangle(NativeArray<ulong> coverage, int binIndex, float2 p0, float2 p1, float2 p2)
		{
			SoftwareOcclusionBinCoverageState softwareOcclusionBinCoverageState = default;
			SoftwareOcclusionRasterizer.RasterizeTriangle((coverage), (binIndex), (p0), (p1), (p2), ref *(SoftwareOcclusionBinCoverageState*)((UIntPtr)(&softwareOcclusionBinCoverageState)));
		}

		internal static bool RasterizeTriangle(NativeArray<ulong> coverage, int binIndex, float2 p0, float2 p1, float2 p2, ref SoftwareOcclusionBinCoverageState coverageState)
		{
			float num = Edge(p0, p1, p2);
			if (!math.isfinite(num) || math.abs(num) < 1E-05f || (uint)binIndex >= 6u)
			{
				return false;
			}
			int num2 = binIndex * 64;
			int num3 = math.clamp((int)math.ceil(math.min(p0.x, math.min(p1.x, p2.x)) - 0.5f), num2, num2 + 64 - 1);
			int num4 = math.clamp((int)math.floor(math.max(p0.x, math.max(p1.x, p2.x)) - 0.5f), num2, num2 + 64 - 1);
			int num5 = math.clamp((int)math.ceil(math.min(p0.y, math.min(p1.y, p2.y)) - 0.5f), 0, 255);
			int num6 = math.clamp((int)math.floor(math.max(p0.y, math.max(p1.y, p2.y)) - 0.5f), 0, 255);
			if (num3 > num4 || num5 > num6)
			{
				return false;
			}
			if (coverageState.IsFullyCovered)
			{
				return true;
			}
			bool positive = num > 0f;
			int num7 = math.min(num6, 127);
			if (num5 <= num7 && !coverageState.IsLowerTileFullyCovered)
			{
				RasterizeRows(coverage, binIndex, p0, p1, p2, positive, num3, num4, num5, num7, ref coverageState);
				if (coverageState.IsFullyCovered)
				{
					return true;
				}
			}
			int num8 = math.max(num5, 128);
			if (num8 <= num6 && !coverageState.IsUpperTileFullyCovered)
			{
				RasterizeRows(coverage, binIndex, p0, p1, p2, positive, num3, num4, num8, num6, ref coverageState);
				if (coverageState.IsFullyCovered)
				{
					return true;
				}
			}
			return false;
		}

		private static void RasterizeRows(NativeArray<ulong> coverage, int binIndex, float2 p0, float2 p1, float2 p2, bool positive, int minX, int maxX, int minY, int maxY, ref SoftwareOcclusionBinCoverageState coverageState)
		{
			int num = binIndex * 64;
			for (int i = minY; i <= maxY; i++)
			{
				int index = binIndex * 256 + i;
				ulong num2 = coverage[index];
				if (num2 == ulong.MaxValue)
				{
					continue;
				}
				int j;
				for (j = minX; j <= maxX && !PixelCenterInsideTriangle(j, i, p0, p1, p2, positive); j++)
				{
				}
				if (j > maxX)
				{
					continue;
				}
				int num3 = maxX;
				while (num3 > j && !PixelCenterInsideTriangle(num3, i, p0, p1, p2, positive))
				{
					num3--;
				}
				ulong num4 = CreateRangeMask(j - num, num3 - num);
				ulong num5 = (coverage[index] = num2 | num4);
				if (num5 == ulong.MaxValue)
				{
					coverageState.AddFullRow(i);
					if ((i < 128) ? coverageState.IsLowerTileFullyCovered : coverageState.IsUpperTileFullyCovered)
					{
						break;
					}
				}
			}
		}

		public unsafe static bool IsRectangleVisible(NativeArray<ulong> coverage, int binIndex, int minX, int minY, int maxX, int maxY)
		{
			SoftwareOcclusionBinCoverageState softwareOcclusionBinCoverageState = default;
			return SoftwareOcclusionRasterizer.IsRectangleVisible((coverage), (binIndex), (minX), (minY), (maxX), (maxY), in *(SoftwareOcclusionBinCoverageState*)((UIntPtr)(&softwareOcclusionBinCoverageState)));
		}

		internal static bool IsRectangleVisible(NativeArray<ulong> coverage, int binIndex, int minX, int minY, int maxX, int maxY, in SoftwareOcclusionBinCoverageState coverageState)
		{
			if ((uint)binIndex >= 6u)
			{
				return true;
			}
			int num = binIndex * 64;
			int b = num + 64 - 1;
			minX = math.clamp(minX, num, b);
			maxX = math.clamp(maxX, num, b);
			minY = math.clamp(minY, 0, 255);
			maxY = math.clamp(maxY, 0, 255);
			if (minX > maxX || minY > maxY)
			{
				return true;
			}
			ulong queryMask = CreateRangeMask(minX - num, maxX - num);
			if (!coverageState.IsLowerTileFullyCovered && !coverageState.IsUpperTileFullyCovered)
			{
				return IsRectangleVisibleInRows(coverage, binIndex, queryMask, minY, maxY);
			}
			int num2 = math.min(maxY, 127);
			if (minY <= num2 && !coverageState.IsLowerTileFullyCovered && IsRectangleVisibleInRows(coverage, binIndex, queryMask, minY, num2))
			{
				return true;
			}
			int num3 = math.max(minY, 128);
			if (num3 <= maxY && !coverageState.IsUpperTileFullyCovered && IsRectangleVisibleInRows(coverage, binIndex, queryMask, num3, maxY))
			{
				return true;
			}
			return false;
		}

		private static bool IsRectangleVisibleInRows(NativeArray<ulong> coverage, int binIndex, ulong queryMask, int minY, int maxY)
		{
			for (int i = minY; i <= maxY; i++)
			{
				if ((~coverage[binIndex * 256 + i] & queryMask) != 0L)
				{
					return true;
				}
			}
			return false;
		}

		public unsafe static bool IsConvexHullVisible(NativeArray<ulong> coverage, int binIndex, in FixedList128Bytes<float2> convexHull, int minX, int minY, int maxX, int maxY, int expandPixels)
		{
			SoftwareOcclusionBinCoverageState softwareOcclusionBinCoverageState = default;
			return SoftwareOcclusionRasterizer.IsConvexHullVisible((coverage), (binIndex), in *(FixedList128Bytes<float2>*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref convexHull)), (minX), (minY), (maxX), (maxY), (expandPixels), in *(SoftwareOcclusionBinCoverageState*)((UIntPtr)(&softwareOcclusionBinCoverageState)));
		}

		internal static bool IsConvexHullVisible(NativeArray<ulong> coverage, int binIndex, in FixedList128Bytes<float2> convexHull, int minX, int minY, int maxX, int maxY, int expandPixels, in SoftwareOcclusionBinCoverageState coverageState)
		{
			if ((uint)binIndex >= 6u || convexHull.Length < 3)
			{
				return true;
			}
			int num = binIndex * 64;
			int binMaxX = num + 64 - 1;
			if (!coverageState.IsLowerTileFullyCovered && !coverageState.IsUpperTileFullyCovered)
			{
				return IsConvexHullVisibleInRows(coverage, binIndex, in convexHull, minX, minY, maxX, maxY, expandPixels, num, binMaxX);
			}
			int num2 = math.min(maxY, 127);
			if (minY <= num2 && !coverageState.IsLowerTileFullyCovered && IsConvexHullVisibleInRows(coverage, binIndex, in convexHull, minX, minY, maxX, num2, expandPixels, num, binMaxX))
			{
				return true;
			}
			int num3 = math.max(minY, 128);
			if (num3 <= maxY && !coverageState.IsUpperTileFullyCovered && IsConvexHullVisibleInRows(coverage, binIndex, in convexHull, minX, num3, maxX, maxY, expandPixels, num, binMaxX))
			{
				return true;
			}
			return false;
		}

		private static bool IsConvexHullVisibleInRows(NativeArray<ulong> coverage, int binIndex, in FixedList128Bytes<float2> convexHull, int minX, int minY, int maxX, int maxY, int expandPixels, int binMinX, int binMaxX)
		{
			int num = math.max(minX, binMinX);
			int num2 = math.min(maxX, binMaxX);
			if (num > num2)
			{
				return false;
			}
			ulong num3 = CreateRangeMask(num - binMinX, num2 - binMinX);
			for (int i = minY; i <= maxY; i++)
			{
				ulong num4 = ~coverage[binIndex * 256 + i] & num3;
				if (num4 == 0L || !TryGetExpandedConvexRowRange(in convexHull, i, expandPixels, out var minX2, out var maxX2))
				{
					continue;
				}
				int num5 = math.max(num, minX2);
				int num6 = math.min(num2, maxX2);
				if (num5 <= num6)
				{
					ulong num7 = CreateRangeMask(num5 - binMinX, num6 - binMinX);
					if ((num4 & num7) != 0L)
					{
						return true;
					}
				}
			}
			return false;
		}

		internal static bool TryGetExpandedConvexRowRange(in FixedList128Bytes<float2> convexHull, int row, int expandPixels, out int minX, out int maxX)
		{
			int num = math.max(0, expandPixels);
			float stripMinY = row - num;
			float stripMaxY = (float)(row + num) + 1f;
			if (!TryGetConvexCellRange(in convexHull, stripMinY, stripMaxY, out var minCellX, out var maxCellX))
			{
				minX = 0;
				maxX = -1;
				return false;
			}
			minX = math.clamp(minCellX - num, 0, 383);
			maxX = math.clamp(maxCellX + num, 0, 383);
			return minX <= maxX;
		}

		private static bool TryGetConvexCellRange(in FixedList128Bytes<float2> convexHull, float stripMinY, float stripMaxY, out int minCellX, out int maxCellX)
		{
			float minX = float.MaxValue;
			float maxX = float.MinValue;
			bool found = false;
			for (int i = 0; i < convexHull.Length; i++)
			{
				float2 start = convexHull[i];
				if (start.y >= stripMinY - 1E-05f && start.y <= stripMaxY + 1E-05f)
				{
					IncludeX(start.x, ref found, ref minX, ref maxX);
				}
				float2 end = convexHull[(i + 1) % convexHull.Length];
				IncludeEdgeIntersectionX(start, end, stripMinY, ref found, ref minX, ref maxX);
				IncludeEdgeIntersectionX(start, end, stripMaxY, ref found, ref minX, ref maxX);
			}
			if (!found)
			{
				minCellX = 0;
				maxCellX = -1;
				return false;
			}
			minCellX = (int)math.ceil(minX - 1f - 1E-05f);
			maxCellX = (int)math.floor(maxX + 1E-05f);
			return minCellX <= maxCellX;
		}

		private static void IncludeEdgeIntersectionX(float2 start, float2 end, float y, ref bool found, ref float minX, ref float maxX)
		{
			float num = math.min(start.y, end.y);
			float num2 = math.max(start.y, end.y);
			float num3 = end.y - start.y;
			if (!(y < num - 1E-06f) && !(y > num2 + 1E-06f) && !(math.abs(num3) <= 1E-06f))
			{
				float s = math.clamp((y - start.y) / num3, 0f, 1f);
				IncludeX(math.lerp(start.x, end.x, s), ref found, ref minX, ref maxX);
			}
		}

		private static void IncludeX(float x, ref bool found, ref float minX, ref float maxX)
		{
			minX = math.min(minX, x);
			maxX = math.max(maxX, x);
			found = true;
		}

		private static bool PixelCenterInsideTriangle(int x, int y, float2 p0, float2 p1, float2 p2, bool positive)
		{
			return PointInside(new float2((float)x + 0.5f, (float)y + 0.5f), p0, p1, p2, positive);
		}

		private static bool PointInside(float2 point, float2 p0, float2 p1, float2 p2, bool positive)
		{
			float num = Edge(p0, p1, point);
			float num2 = Edge(p1, p2, point);
			float num3 = Edge(p2, p0, point);
			if (!positive)
			{
				if (num <= 0f && num2 <= 0f)
				{
					return num3 <= 0f;
				}
				return false;
			}
			if (num >= 0f && num2 >= 0f)
			{
				return num3 >= 0f;
			}
			return false;
		}

		private static float Edge(float2 a, float2 b, float2 point)
		{
			float2 float5 = b - a;
			float2 float6 = point - a;
			return float5.x * float6.y - float5.y * float6.x;
		}

		internal static ulong CreateRangeMask(int minBit, int maxBit)
		{
			int num = maxBit - minBit + 1;
			if (num >= 64)
			{
				return ulong.MaxValue;
			}
			return (ulong)((1L << num) - 1 << minBit);
		}
	}
}
