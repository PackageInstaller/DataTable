using System;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal readonly struct HlodTileCoord : IEquatable<HlodTileCoord>
{
	public readonly HlodLevel Level;

	public readonly int2 Xz;

	public HlodTileCoord(HlodLevel level, int2 xz)
	{
		Level = level;
		Xz = xz;
	}

	public HlodTileCoord(HlodLevel level, int x, int z)
	{
		Level = level;
		Xz = new int2(x, z);
	}

	public bool Equals(HlodTileCoord other)
	{
		if (Level == other.Level)
		{
			return math.all(Xz == other.Xz);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HlodTileCoord other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((int)Level * 397) ^ Xz.GetHashCode();
	}

	public static bool operator ==(HlodTileCoord left, HlodTileCoord right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(HlodTileCoord left, HlodTileCoord right)
	{
		return !left.Equals(right);
	}

	public int3 ToIndex()
	{
		return new int3((int)Level, Xz.x, Xz.y);
	}

	public override string ToString()
	{
		return $"HLOD{(int)Level}({Xz.x},{Xz.y})";
	}
}
