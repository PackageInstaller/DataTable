using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class CarriedByComponent : BaseComponent
{
	public uint CarrierEntityID;

	public float3 CarriedRelativePosition;

	public float3 CarriedRelativeRot;

	[DontSerialize]
	public bool IsIgnoreAComparePosition;

	[DontSerialize]
	public uint EnterFrame;

	[DontSerialize]
	public bool isKccType;

	[DontSerialize]
	public float3 CarriedEnterPos;

	[DontSerialize]
	public float3 CarriedEnterRot;

	[DontSerialize]
	public float3 CarrieyEnterPos;

	[DontSerialize]
	public float3 CarrieyEnterRot;

	public override void OnReset()
	{
		isKccType = false;
		IsIgnoreAComparePosition = false;
		EnterFrame = 0u;
		CarrierEntityID = 0u;
		CarriedEnterPos = float3.zero;
		CarriedEnterRot = float3.zero;
		CarrieyEnterPos = float3.zero;
		CarrieyEnterRot = float3.zero;
		CarriedRelativePosition = float3.zero;
		CarriedRelativeRot = float3.zero;
	}
}
