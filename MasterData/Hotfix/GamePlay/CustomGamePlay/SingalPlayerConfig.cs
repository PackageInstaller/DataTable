using System;

namespace CustomGamePlay;

[Serializable]
public class SingalPlayerConfig
{
	public Seliz_float3 PlayerSpawnPoint;

	public Seliz_float3 PlayerSpawnRotation;

	public uint GroupId;

	public uint Index;

	public uint Radius;

	public int AreaId;

	public int DynamicIndex;

	public string DebugInfo;
}
