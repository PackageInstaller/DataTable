using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class ViewEntityConst
{
	public const float AnimRotationThreshold = 8f;

	public const float QuickenStepThreshold = 2f;

	public const float CharacterRadius = 0.3f;

	public const float CharacterHeight = 1f;

	public const float EntityRotationSpeed = 180f;

	public const float CheckInteractInterval = 0.1f;

	public const float InteractDistance = 1f;

	public const float InteractPrivilegeRange = 0.2f;

	public const float InteractDistanceWeight = 20f;

	public const float BrakeSpeedRatio = 0.75f;

	public const int DefaultInteractTypeCid = 999;

	public const int SwitchLeaderEffect = 100030;

	public const int TeleportEffect = 100032;

	public const float DefaultMoveAccelerationTime = 0.15f;

	public const float DefaultMoveDecelerationTime = 0.25f;

	public const float RotateDurationAfterMove = 1f;

	public const float PlayerRoomUpdateInterval = 0.5f;

	public const string MonsterAlertAudioAisacKey = "MonsterAlertLevel";

	public const int MonsterAlertAisacFrameRate = 30;

	public const float MonsterAlertAisacDeltaTime = 1f / 30f;

	public static Vector3 CharacterObbSize { get; } = new Vector3(0.1f, 1f, 0.1f);
}
