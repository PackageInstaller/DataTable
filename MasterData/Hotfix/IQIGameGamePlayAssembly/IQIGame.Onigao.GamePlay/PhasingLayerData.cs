using System;

namespace IQIGame.Onigao.GamePlay;

public struct PhasingLayerData(int layer, int priority) : IEquatable<PhasingLayerData>
{
	public static PhasingLayerData Default = new PhasingLayerData(0, 0);

	public int layer = layer;

	public int priority = priority;

	public override bool Equals(object obj)
	{
		if (obj is PhasingLayerData other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(PhasingLayerData other)
	{
		if (layer == other.layer)
		{
			return priority == other.priority;
		}
		return false;
	}

	public static bool operator ==(PhasingLayerData left, PhasingLayerData right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(PhasingLayerData left, PhasingLayerData right)
	{
		return !left.Equals(right);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(layer, priority);
	}

	public void Deconstruct(out int layer, out int priority)
	{
		layer = this.layer;
		priority = this.priority;
	}
}
