using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerAntiCheatStateComponent : BaseComponent
{
	public bool WasAlive;

	public bool JustTeleported;

	public float3 LastCheckedPosition;

	public uint LastCheckedFrame;

	public float MaxSpeedExceededCount;

	public float3 LastGroundedPosition;

	public int NoclipSuspicion;

	public float TimeExceedingSpeed;

	public float LastSpeedCheckTime;

	public const float SUSTAINED_SPEED_DURATION_THRESHOLD = 1f;

	public const float SUSPICION_RESET_TIME = 2f;

	public bool WasGrounded;

	public float TimeInAir;

	public uint ConsecutiveJumps;

	public float MaxAirTimeExceededCount;

	public float LastCheckedVelocityY;

	public uint LastJumpInputFrame;

	public uint LastDashInputFrame;

	public float TotalRotationDelta;

	public int RotationSpikeCount;

	public Queue<float2> RotationInputHistory;

	public int TotalShots;

	public int Headshots;

	public float AbnormalHeadshotRateSuspicion;

	public int FireInputSinceLastCheck;

	public int ShotsFiredSinceLastCheck;

	public float LastFireInputTime;

	public float FireRateViolationSuspicion;

	public float LastAimToggleTime;

	public int AimToggleSpikeCount;

	public bool IsCurFrameCheatINPUT()
	{
		return false;
	}

	public bool IsCurFrameCheatVELOCITY()
	{
		return false;
	}

	public bool IsCurFrameCheatWEAPON()
	{
		return false;
	}

	public bool IsCurFrameCheatPOSITION()
	{
		return false;
	}

	public override void OnReset()
	{
	}
}
