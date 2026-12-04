using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public struct DriftPlatformSpawnInfo
{
	public string EventName = string.Empty;

	public int InstanceId = 0;

	public bool IsDynamic = false;

	public float3 SpawnPos = default;

	public float3 SpawnRot = default;

	public float3 SpawnScale = default;

	public float3 Center = float3.zero;

	public float Radius = 1f;

	public float3 HalfExtents = float3.zero;

	public List<float3> RoadTargets = new List<float3>();

	public float FirstDelayTime = 0f;

	public float MidwayDelayTime = 0f;

	public float LastDelayTime = 0f;

	public float TransCostTime = 0f;

	public EDriftPlatformRoadMoveType RoadMoveType = (EDriftPlatformRoadMoveType)0;

	public int DoorStateOfStart = 0;

	public int DoorStateOfStop = 0;

	public DriftPlatformSpawnInfo()
	{
	}
}
