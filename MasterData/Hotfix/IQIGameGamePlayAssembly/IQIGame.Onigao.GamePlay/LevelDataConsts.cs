using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class LevelDataConsts
{
	public const float MoveSyncInterval = 0.2f;

	public const float JumpCheckTime = 0.2f;

	public const float JumpDirRange = 45f;

	public const float QuadTreeSearchHalfSize = 5f;

	public const float EntitySmoothStepRotation = 360f;

	public const float StopStepDistance = 0.001f;

	public const float OcclusionCheckInteval = 0.1f;

	public const float ElevatorFenceHeight = 1f;

	public const int HitEffect = 100029;

	public const float HitEffectDuration = 0.5f;

	public const float InteractHitDelay = 0.3f;

	public const float DefaultDarkroomExposure = -8f;

	public const float DefaultDarkroomVignetteIntensity = 0.9f;

	public const float DefaultDarkroomVignetteSmoothness = 1f;

	public const int AttackActionID = 1;

	public static readonly HashSet<EntityOccupationStatus> ForbiddenInteractOccupationState = new HashSet<EntityOccupationStatus>
	{
		EntityOccupationStatus.SpeechBubble,
		EntityOccupationStatus.UseElevator,
		EntityOccupationStatus.BeingPush,
		EntityOccupationStatus.Dialog,
		EntityOccupationStatus.Battle,
		EntityOccupationStatus.ItemSubmit
	};

	public static readonly HashSet<EntityOccupationStatus> HideDefaultUIOccupationState = new HashSet<EntityOccupationStatus> { EntityOccupationStatus.CameraMotion };
}
