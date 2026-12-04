using System;

namespace IQIGame.Onigao.GamePlay;

internal readonly struct HomeLandWallSurfaceCellKey(HomeLandWallSpanId spanId, HomeLandWallSurfaceSide side, int u, int v, int layer) : IEquatable<HomeLandWallSurfaceCellKey>
{
	public readonly HomeLandWallSpanId SpanId = spanId;

	public readonly HomeLandWallSurfaceSide Side = side;

	public readonly int U = u;

	public readonly int V = v;

	public readonly int Layer = layer;

	public bool Equals(HomeLandWallSurfaceCellKey other)
	{
		if (SpanId.Equals(other.SpanId) && Side == other.Side && U == other.U && V == other.V)
		{
			return Layer == other.Layer;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallSurfaceCellKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((((((uint)(SpanId.GetHashCode() * 397) ^ (uint)Side) * 397) ^ (uint)U) * 397) ^ (uint)V) * 397) ^ Layer;
	}
}
