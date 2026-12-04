using System;
using Newtonsoft.Json;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public sealed class HomeLandFloorTileData
{
	public int floor;

	public int x;

	public int y;

	public int tileCid;

	private const int XShift = 8;

	private const int FloorShift = 16;

	private const int ByteMask = 255;

	[JsonIgnore]
	public int PackedKey => PackKey(floor, x, y);

	public static int PackKey(int floor, int x, int y)
	{
		return (floor << 16) | (x << 8) | y;
	}

	public static void UnpackKey(int packedKey, out int floor, out int x, out int y)
	{
		floor = (packedKey >> 16) & 0xFF;
		x = (packedKey >> 8) & 0xFF;
		y = packedKey & 0xFF;
	}

	public static bool IsSupportedTileCid(int tileCid)
	{
		if (tileCid >= 0)
		{
			return tileCid <= 2;
		}
		return false;
	}

	public static bool IsValid(int floor, int x, int y, int tileCid)
	{
		if (floor >= 1 && floor <= 3 && x >= 0 && x < HomelandConstant.RowCount && y >= 0 && y < HomelandConstant.ColumnCount)
		{
			return IsSupportedTileCid(tileCid);
		}
		return false;
	}

	public void CopyFrom(HomeLandFloorTileData source)
	{
		floor = source.floor;
		x = source.x;
		y = source.y;
		tileCid = source.tileCid;
	}

	public HomeLandFloorTileData CreateCopy()
	{
		HomeLandFloorTileData homeLandFloorTileData = new HomeLandFloorTileData();
		homeLandFloorTileData.CopyFrom(this);
		return homeLandFloorTileData;
	}

	public static HomeLandFloorTileData CreateFromPackedKey(int packedKey, int tileCid)
	{
		UnpackKey(packedKey, out var num, out var num2, out var num3);
		if (tileCid <= 0 || !IsValid(num, num2, num3, tileCid))
		{
			return null;
		}
		return new HomeLandFloorTileData
		{
			floor = num,
			x = num2,
			y = num3,
			tileCid = tileCid
		};
	}
}
