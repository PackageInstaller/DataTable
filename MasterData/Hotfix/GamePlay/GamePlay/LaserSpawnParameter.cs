using CSnap.Core;
using CSnap.Math;

namespace GamePlay;

public class LaserSpawnParameter : EntitySpawnParameters
{
	public float3 LogicPosition;

	public float3 StartPosition;

	public float3 EndPosition;

	public uint CasterID;

	public uint OwnerID;

	public int LaserID;

	protected override void OnReset()
	{
		LogicPosition = float3.zero;
		StartPosition = float3.zero;
		EndPosition = float3.zero;
		CasterID = 0u;
		OwnerID = 0u;
		LaserID = 0;
	}
}
