using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallConnectionKey : IEquatable<HomeLandWallConnectionKey>
{
	public readonly HomeLandWallPortId PortA;

	public readonly HomeLandWallPortId PortB;

	public HomeLandWallConnectionKey(HomeLandWallPortId portA, HomeLandWallPortId portB)
	{
		if (portA.CompareTo(portB) <= 0)
		{
			PortA = portA;
			PortB = portB;
		}
		else
		{
			PortA = portB;
			PortB = portA;
		}
	}

	public bool Equals(HomeLandWallConnectionKey other)
	{
		if (PortA.Equals(other.PortA))
		{
			return PortB.Equals(other.PortB);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallConnectionKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (PortA.GetHashCode() * 397) ^ PortB.GetHashCode();
	}

	public override string ToString()
	{
		return $"{PortA}<->{PortB}";
	}
}
