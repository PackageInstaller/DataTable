using CSnap.Math;

namespace CustomGamePlay;

public struct FWaypointDataHandle(FOctreeWaypointData inWaypointData, float3 inLocation)
{
	public FOctreeWaypointData WaypointData = inWaypointData;

	public float3 Location = inLocation;
}
