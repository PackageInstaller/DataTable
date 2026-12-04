using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class VelocityComponent : BaseComponent
{
	[SerializeAsHalf]
	public float3 DesiredVelocity;

	[SerializeAsHalf]
	public float3 ActualVelocity;

	[SerializeAsHalf]
	public float DesiredMaxSpeed;

	public int VelocityPropertyMaskValue;

	[DontSerialize]
	public float3 BaseGravity = DefaultGravity;

	[DontSerialize]
	private static float3 DefaultGravity = new float3(0f, 19.6f, 0f);

	[DontSerialize]
	public float3 OverrideGravity;

	[DontSerialize]
	public bool UnTickable;

	public const int kBitIsGrounded = 1;

	public const int kBitIsVelocityMutation = 2;

	public const int kBitUseOverrideGravity = 4;

	[DontSerialize]
	public bool init;

	[DontSerialize]
	public float3 LastFrameVelocity;

	[DontSerialize]
	public float3 LastFrameDesiredVelocity;

	public bool UseOverrideGravity
	{
		get
		{
			return Bitwise.GetBit(VelocityPropertyMaskValue, 4);
		}
		set
		{
			VelocityPropertyMaskValue = Bitwise.SetBit(VelocityPropertyMaskValue, 4, value);
		}
	}

	public bool IsGrounded
	{
		get
		{
			return Bitwise.GetBit(VelocityPropertyMaskValue, 1);
		}
		set
		{
			VelocityPropertyMaskValue = Bitwise.SetBit(VelocityPropertyMaskValue, 1, value);
		}
	}

	public bool IsVelocityMutation
	{
		get
		{
			return Bitwise.GetBit(VelocityPropertyMaskValue, 2);
		}
		set
		{
			VelocityPropertyMaskValue = Bitwise.SetBit(VelocityPropertyMaskValue, 2, value);
		}
	}

	public override void OnReset()
	{
		UnTickable = false;
		DesiredVelocity = float3.zero;
		DesiredMaxSpeed = 0f;
		LastFrameDesiredVelocity = float3.zero;
		VelocityPropertyMaskValue = 0;
		ActualVelocity = float3.zero;
		LastFrameVelocity = float3.zero;
		OverrideGravity = float3.zero;
		BaseGravity = DefaultGravity;
	}
}
