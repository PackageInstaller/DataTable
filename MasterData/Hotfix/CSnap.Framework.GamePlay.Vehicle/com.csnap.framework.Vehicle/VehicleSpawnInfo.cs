using CSnap.Math;
using CustomGamePlay;

namespace com.csnap.framework.Vehicle;

public struct VehicleSpawnInfo
{
	public int instanceId;

	public bool isDynamic;

	public float3 SpawnPos;

	public float3 SpawnRot;

	public float3 SpawnScale;

	public EBoundaryListenerShape ListenerShape;

	public float3 Center;

	public float Radius;

	public float3 HalfExtents;
}
