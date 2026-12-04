using CSnap.Math;

namespace CSnap.Gameplay;

internal struct LerpDestination
{
	public float3 Position;

	public float3 SpeedDir;

	public float Speed;

	public bool HasReach;

	public bool IsRefByVelocityMutation;

	public bool IsVelocityMutation;

	public bool IsDirectionsOpposite;
}
