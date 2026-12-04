using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.InputCommand, EReplicationCondition.AlwaysRep, true)]
public class PlayerAimViewComponent : BaseComponent
{
	[SerializeAsHalf]
	public float3 LogicAimRotation;

	[DontSerialize]
	public bool KeepAimAt;

	[DontSerialize]
	public float3 KeepAimAtPosition;

	[DontSerialize]
	public float RawZoomMagnification;

	[DontSerialize]
	public float3 RelativeCameraAimPoint;

	[DontSerialize]
	public bool KeepAimPoint;

	[DontSerialize]
	public float3 CameraAimRotation;

	[DontSerialize]
	public bool RoleScalable;

	[DontSerialize]
	public bool WeaponScalable;

	[DontSerialize]
	public float CurrentRotationAngleSpeed;

	[DontSerialize]
	public float ZoomMagnification;

	public byte rotationMode;

	[SerializeAsHalf]
	public float3 AbilityTargetPosition;

	[SerializeAsHalf]
	public float3 AbilityTargetRotation;

	public uint AbilityTargetEntityId;

	public uint AbilityReportCommandFrame;

	public ERotationMode RotationMode
	{
		get
		{
			return (ERotationMode)rotationMode;
		}
		set
		{
			rotationMode = (byte)value;
		}
	}

	private void OnResetDontSerialize()
	{
		CameraAimRotation = float3.zero;
		RelativeCameraAimPoint = float3.zero;
		KeepAimPoint = false;
		RoleScalable = false;
		WeaponScalable = false;
		KeepAimAt = false;
		KeepAimAtPosition = float3.zero;
		RawZoomMagnification = 1f;
		ZoomMagnification = 1f;
		AbilityTargetPosition = float3.zero;
		AbilityTargetRotation = float3.zero;
		AbilityTargetEntityId = 0u;
		AbilityReportCommandFrame = 0u;
		rotationMode = 0;
	}

	public override void OnReset()
	{
		OnResetDontSerialize();
		LogicAimRotation = float3.zero;
	}
}
