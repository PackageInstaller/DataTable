using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Streaming.HLOD.Runtime;

public readonly struct HlodRuntimeLayout
{
	public const int BrgLevel = -1;

	public const int MinHlod2Radius = 2;

	public readonly bool isMobile;

	public readonly int brgTileSize;

	public readonly int hlod0TileSize;

	public readonly int hlod0PerBrgAxis;

	public readonly int brgRadius;

	public readonly int hlod0ParentRadius;

	public readonly int hlod1ParentRadius;

	public readonly int hlod2Radius;

	public int Hlod0ChildCount => hlod0PerBrgAxis * hlod0PerBrgAxis;

	public byte Hlod0SpatialMask => (byte)((1 << Hlod0ChildCount) - 1);

	private HlodRuntimeLayout(bool isMobile, int brgTileSize, int hlod0TileSize, int hlod0PerBrgAxis, int brgRadius, int hlod0ParentRadius, int hlod1ParentRadius, int hlod2Radius)
	{
		this.isMobile = isMobile;
		this.brgTileSize = brgTileSize;
		this.hlod0TileSize = hlod0TileSize;
		this.hlod0PerBrgAxis = hlod0PerBrgAxis;
		this.brgRadius = brgRadius;
		this.hlod0ParentRadius = hlod0ParentRadius;
		this.hlod1ParentRadius = hlod1ParentRadius;
		this.hlod2Radius = math.max(2, hlod2Radius);
	}

	public static HlodRuntimeLayout CreateMobile(int hlod2Radius)
	{
		return new HlodRuntimeLayout(isMobile: true, 128, 128, 1, 2, 2, 1, hlod2Radius);
	}

	public static HlodRuntimeLayout CreateStandalone(int hlod2Radius)
	{
		return new HlodRuntimeLayout(isMobile: false, 512, 256, 2, 1, 2, 1, hlod2Radius);
	}

	public HlodRuntimeLayout WithHlod2Radius(int radius)
	{
		return new HlodRuntimeLayout(isMobile, brgTileSize, hlod0TileSize, hlod0PerBrgAxis, brgRadius, hlod0ParentRadius, hlod1ParentRadius, radius);
	}

	public int GetHlodTileSize(int level)
	{
		return hlod0TileSize * (1 << level);
	}

	public int GetDebugTileSize(int level)
	{
		if (level != -1)
		{
			return GetHlodTileSize(level);
		}
		return brgTileSize;
	}

	public int2 GetCameraBrgIndex(float3 worldPosition)
	{
		return WorldToTile(worldPosition, brgTileSize);
	}

	internal BrgTileCoord GetCameraBrgCoord(float3 worldPosition)
	{
		return new BrgTileCoord(GetCameraBrgIndex(worldPosition));
	}

	public int2 GetCameraHlodIndex(float3 worldPosition, int level)
	{
		return WorldToTile(worldPosition, GetHlodTileSize(level));
	}

	internal HlodTileCoord GetCameraHlodCoord(float3 worldPosition, HlodLevel level)
	{
		return new HlodTileCoord(level, GetCameraHlodIndex(worldPosition, (int)level));
	}

	public int2 GetHlod0Child(int2 brgXz, int childIndex)
	{
		int x = childIndex % hlod0PerBrgAxis;
		int y = childIndex / hlod0PerBrgAxis;
		return brgXz * hlod0PerBrgAxis + new int2(x, y);
	}

	internal HlodTileCoord GetHlod0Child(BrgTileCoord brgTile, int childIndex)
	{
		return new HlodTileCoord(HlodLevel.Hlod0, GetHlod0Child(brgTile.Xz, childIndex));
	}

	public int2 Hlod0ToBrg(int2 hlod0Xz)
	{
		return new int2(FloorDiv(hlod0Xz.x, hlod0PerBrgAxis), FloorDiv(hlod0Xz.y, hlod0PerBrgAxis));
	}

	internal BrgTileCoord Hlod0ToBrg(HlodTileCoord hlod0Tile)
	{
		return new BrgTileCoord(Hlod0ToBrg(hlod0Tile.Xz));
	}

	public int GetHlod0ChildIndex(int2 brgXz, int2 hlod0Xz)
	{
		int2 int5 = hlod0Xz - brgXz * hlod0PerBrgAxis;
		if ((uint)int5.x >= (uint)hlod0PerBrgAxis || (uint)int5.y >= (uint)hlod0PerBrgAxis)
		{
			return -1;
		}
		return int5.y * hlod0PerBrgAxis + int5.x;
	}

	public int2 BrgToHlod1(int2 brgXz)
	{
		int2 int5 = brgXz * hlod0PerBrgAxis;
		return new int2(FloorDiv(int5.x, 2), FloorDiv(int5.y, 2));
	}

	public int2 BrgToHlod2(int2 brgXz)
	{
		int2 int5 = BrgToHlod1(brgXz);
		return new int2(FloorDiv(int5.x, 2), FloorDiv(int5.y, 2));
	}

	public void FillTileIndexes(float3 cameraPosition, int resolvedBrgRadius, int resolvedHlod0ParentRadius, int resolvedHlod1ParentRadius, int resolvedHlod2Radius, NativeList<int3> brgIndexes, NativeList<int3> hlod0Indexes, NativeList<int3> hlod1Indexes, NativeList<int3> hlod2Indexes)
	{
		int2 cameraBrgIndex = GetCameraBrgIndex(cameraPosition);
		int2 cameraHlodIndex = GetCameraHlodIndex(cameraPosition, 1);
		int2 cameraHlodIndex2 = GetCameraHlodIndex(cameraPosition, 2);
		brgIndexes.Clear();
		hlod0Indexes.Clear();
		hlod1Indexes.Clear();
		hlod2Indexes.Clear();
		for (int i = -resolvedBrgRadius; i <= resolvedBrgRadius; i++)
		{
			for (int j = -resolvedBrgRadius; j <= resolvedBrgRadius; j++)
			{
				brgIndexes.Add(new int3(-1, cameraBrgIndex + new int2(j, i)));
			}
		}
		for (int k = -resolvedHlod2Radius; k <= resolvedHlod2Radius; k++)
		{
			for (int l = -resolvedHlod2Radius; l <= resolvedHlod2Radius; l++)
			{
				if (math.abs(l) > resolvedHlod1ParentRadius || math.abs(k) > resolvedHlod1ParentRadius)
				{
					hlod2Indexes.Add(new int3(2, cameraHlodIndex2 + new int2(l, k)));
				}
			}
		}
		int num = 2 * resolvedHlod1ParentRadius + 1;
		int2 int5 = (cameraHlodIndex2 - resolvedHlod1ParentRadius) * 2;
		int num2 = num * 2;
		for (int m = 0; m < num2; m++)
		{
			for (int n = 0; n < num2; n++)
			{
				int2 yz = int5 + new int2(n, m);
				if (math.abs(yz.x - cameraHlodIndex.x) > resolvedHlod0ParentRadius || math.abs(yz.y - cameraHlodIndex.y) > resolvedHlod0ParentRadius)
				{
					hlod1Indexes.Add(new int3(1, yz));
				}
			}
		}
		int num3 = 2 * resolvedHlod0ParentRadius + 1;
		int2 int6 = (cameraHlodIndex - resolvedHlod0ParentRadius) * 2;
		int num4 = num3 * 2;
		for (int num5 = 0; num5 < num4; num5++)
		{
			for (int num6 = 0; num6 < num4; num6++)
			{
				int2 int7 = int6 + new int2(num6, num5);
				int2 int8 = Hlod0ToBrg(int7);
				if (math.abs(int8.x - cameraBrgIndex.x) > resolvedBrgRadius || math.abs(int8.y - cameraBrgIndex.y) > resolvedBrgRadius)
				{
					hlod0Indexes.Add(new int3(0, int7));
				}
			}
		}
	}

	public static int2 GetFineXz(int2 coarseXz, int childIndex)
	{
		int x = childIndex & 1;
		int y = (childIndex >> 1) & 1;
		return coarseXz * 2 + new int2(x, y);
	}

	internal static HlodTileCoord GetFineTile(HlodTileCoord coarseTile, int childIndex)
	{
		return new HlodTileCoord(coarseTile.Level - 1, GetFineXz(coarseTile.Xz, childIndex));
	}

	public static int2 GetCoarseXz(int2 fineXz)
	{
		return new int2(FloorDiv(fineXz.x, 2), FloorDiv(fineXz.y, 2));
	}

	internal static HlodTileCoord GetCoarseTile(HlodTileCoord fineTile)
	{
		return new HlodTileCoord(fineTile.Level + 1, GetCoarseXz(fineTile.Xz));
	}

	public static int FloorDiv(int value, int divisor)
	{
		int num = value / divisor;
		if (value % divisor >= 0)
		{
			return num;
		}
		return num - 1;
	}

	private static int2 WorldToTile(float3 worldPosition, int tileSize)
	{
		return new int2(Mathf.FloorToInt(worldPosition.x / (float)tileSize), Mathf.FloorToInt(worldPosition.z / (float)tileSize));
	}
}
