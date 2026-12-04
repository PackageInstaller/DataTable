using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class SingleDriftPlatformConfig : ISingleSceneExportConfig
{
	public int InstanceId;

	public string EventName;

	public bool IsDynamic;

	public Seliz_float3 SpawnPoint;

	public Seliz_float3 SpawnEuler;

	public Seliz_float3 SpawnScale;

	public Seliz_float3 Center;

	public float Radius;

	public Seliz_float3 Size;

	public string TargetRoadName;

	public List<Seliz_float3> RoadTargetList = new List<Seliz_float3>();

	public float FirstDelayTime;

	public float MidwayDelayTime;

	public float LastDelayTime;

	public float TransCostTime;

	public EDriftPlatformRoadMoveType RoadMoveType;

	public int DoorStateOfStart;

	public int DoorStateOfStop;

	public List<CompositeOrganChildConfig> ChildConfigCollectorList = new List<CompositeOrganChildConfig>();
}
