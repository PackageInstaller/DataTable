using System;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal readonly struct BrgTileCoord : IEquatable<BrgTileCoord>
{
	public readonly int2 Xz;

	public BrgTileCoord(int2 xz)
	{
		Xz = xz;
	}

	public BrgTileCoord(int x, int z)
	{
		Xz = new int2(x, z);
	}

	public bool Equals(BrgTileCoord other)
	{
		return math.all(Xz == other.Xz);
	}

	public override bool Equals(object obj)
	{
		if (obj is BrgTileCoord other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Xz.GetHashCode();
	}

	public static bool operator ==(BrgTileCoord left, BrgTileCoord right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(BrgTileCoord left, BrgTileCoord right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		return $"({Xz.x},{Xz.y})";
	}
}
