using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public struct InteractSpawnInfo
{
	public string EventName = null;

	public int InstanceId = 0;

	public int SubInstanceId = 0;

	public bool IsDynamicNav = false;

	public uint SpawnerId = 0u;

	public int AutoAirBoxId = 0;

	public bool Moveable = false;

	public ECamp Camp = ECamp.kNeutral;

	public uint TeamId = 0u;

	public float3 SpawnPos = default;

	public float3 SpawnRot = default;

	public float3 SpawnScale = default;

	public EBoundaryListenerShape TriggerBoxShape = EBoundaryListenerShape.None;

	public float3 Center = float3.zero;

	public float Radius = 1f;

	public float3 HalfExtents = float3.zero;

	public float3 EffectScaleRatio = new float3(1f, 1f, 1f);

	public List<float2> IrregularPoints = null;

	public float3 TargetPos = default;

	public float3 TargetRot = default;

	public InteractSpawnInfo()
	{
	}
}
