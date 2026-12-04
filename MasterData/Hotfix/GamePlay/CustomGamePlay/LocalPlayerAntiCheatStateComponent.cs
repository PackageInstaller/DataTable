using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class LocalPlayerAntiCheatStateComponent : BaseComponent
{
	public bool WasAlive;

	public bool JustTeleported;

	public float3 LastCheckedPosition;

	public uint LastCheckedFrame;

	public float MaxSpeedExceededCount;

	public float3 LastGroundedPosition;

	public int NoclipSuspicion;

	public uint LastReportFrame_Velocity;

	public float TimeExceedingSpeed;

	public float LastSpeedCheckTime;

	public const float SUSTAINED_SPEED_DURATION_THRESHOLD = 1f;

	public const float SUSPICION_RESET_TIME = 2f;

	public uint LastReportFrame_ExceedingSpeed;

	public bool WasGrounded;

	public float TimeInAir;

	public uint ConsecutiveJumps;

	public float MaxAirTimeExceededCount;

	public float LastCheckedVelocityY;

	public uint LastReportFrame_Fly;

	public uint LastReportFrame_Jump;

	public uint LastReportFrame_InAir;

	public uint LastJumpInputFrame;

	public uint LastDashInputFrame;

	public uint LastReportFrame_InputJump;

	public uint LastReportFrame_InputDash;

	public float TotalRotationDelta;

	public int RotationSpikeCount;

	public Queue<float2> RotationInputHistory;

	public int TotalShots;

	public int Headshots;

	public float AbnormalHeadshotRateSuspicion;

	public float FireRateCheckWindowStartTime;

	public uint FireRateCheckWindowStartFrame;

	public uint ShotsFiredInWindow;

	public float FireRateViolationSuspicion;

	public uint LastFireWeaponEntityID;

	public uint LastReportFrame_Weapon;

	public VersionList<int> FireIndicesInWindow = new VersionList<int>();

	public float LastAimToggleTime;

	public int AimToggleSpikeCount;

	public override void OnReset()
	{
		FireIndicesInWindow.Clear();
	}
}
