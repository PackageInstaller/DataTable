using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class GameGlobalConst
{
	public const int LogicPosScale = 100;

	public const float EntityLogicInterval = 0.2f;

	public static readonly Vector3 FarEnoughPosition = Vector3.one * -100000f;

	public const int SceneDropDetectGroundDistance = 3;

	public const float SceneDropRandomRadius = 0.8f;

	public const float SceneDropThrowSpeed = 0.8f;

	public const float SceneDropBeamDuration = 1f;

	public const float SceneDropFlyToHeroSpeed = 0.5f;

	public const float SmallMapEntitySearchRadius = 10f;
}
