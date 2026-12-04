using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class InteractSingalConfig : ISingleSceneExportConfig
{
	public Seliz_float3 InteractSpawnPoint;

	public Seliz_float3 InteractSpawnRotation;

	public Seliz_float3 InteractSpawnScale;

	public string EventName;

	public int InteractType;

	public bool IsDynamicNav;

	public bool IsDynamicInteract;

	public bool Moveable;

	public int _BelongExportAreaId;

	public bool ClientOnly;

	public ECamp Camp = ECamp.kNeutral;

	public uint TeamId;

	public List<int> LevelUnitBindInfo = new List<int>();

	public float PublicCD;

	public InteractSpawnDataBase InteractSpawnInfor;
}
