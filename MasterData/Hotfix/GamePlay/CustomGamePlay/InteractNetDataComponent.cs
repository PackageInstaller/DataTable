using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class InteractNetDataComponent : BaseComponent
{
	public float3 position;

	public float3 euler;

	public float3 Scale;

	public int InstanceId;

	public int SubInstanceId;

	public uint SpawnerId;

	public string EventName;

	public float3 EffectScaleRatio;

	public uint GroupId;

	public ECamp Camp;

	public bool Moveable;

	[DontSerialize]
	public int AutoAirBoxId;

	[DontSerialize]
	public bool IsDynamicNav;

	[DontSerialize]
	public bool IsAcquireProgressTarget;

	[DontSerialize]
	public float3 TargetPos;

	[DontSerialize]
	public float3 TargetRot;

	public override void OnReset()
	{
		position = float3.zero;
		euler = float3.zero;
		Scale = float3.zero;
		InstanceId = -1;
		EventName = string.Empty;
		IsAcquireProgressTarget = false;
		IsDynamicNav = false;
		EffectScaleRatio = float3.zero;
		SpawnerId = 0u;
		GroupId = 0u;
		SubInstanceId = 0;
		AutoAirBoxId = -1;
		Camp = ECamp.kNone;
		Moveable = false;
		TargetPos = float3.zero;
		TargetRot = float3.zero;
	}
}
