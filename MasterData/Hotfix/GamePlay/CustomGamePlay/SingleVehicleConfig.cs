using System;

namespace CustomGamePlay;

[Serializable]
public class SingleVehicleConfig : ISingleSceneExportConfig
{
	public int instanceId;

	public string eventName;

	public bool isDynamic;

	public Seliz_float3 VehicleSpawnPoint;

	public Seliz_float3 VehicleSpawnRotation;

	public Seliz_float3 VehicleSpawnScale;

	public Seliz_float3 Center;

	public float radius;

	public Seliz_float3 Size;
}
