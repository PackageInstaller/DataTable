using System;
using CSnap.Math;

namespace CustomGamePlay;

public interface IDispatchArea : IEquatable<IDispatchArea>
{
	float3 WorldPosition { get; }

	float3 Size { get; }

	bool IsValid { get; }

	float3 LocalSize { get; }

	float3 LocalCenter { get; }

	int AreaMask { get; }

	int MinRole { get; }

	int MaxRole { get; }

	float WaypointScoreChange { get; }

	bool IEquatable<IDispatchArea>.Equals(IDispatchArea other)
	{
		float num = 0.01f;
		if (math.abs(math.distancesq(WorldPosition, other.WorldPosition)) <= num)
		{
			return math.abs(math.distancesq(Size, other.Size)) <= num;
		}
		return false;
	}
}
