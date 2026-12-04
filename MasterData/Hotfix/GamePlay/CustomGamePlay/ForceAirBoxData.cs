using CSnap.Math;

namespace CustomGamePlay;

public struct ForceAirBoxData
{
	public int GroupId;

	public float3 Position;

	public float3 Euler;

	public float3 Scale;

	public float3 DirCenterPos;

	public float2 TillingScale;

	public float2 TillingOffset;

	public AirBoxBlockType PlayerBlockType;

	public AirBoxBlockType MonsterBlockType;

	public AirBoxBlockType EnemyBlockType;

	public int TeamId;

	public bool ShowEff;
}
