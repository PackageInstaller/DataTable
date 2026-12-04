using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIBattle
{
	public const float ViewMoveSpeed = 2.5f;

	public const float ViewMonsterSpeed = 2.5f;

	public const float CameraMoveRate = 0.0012f;

	public const float CameraRotateRate = 0.2f;

	public const float TurnStartWait = 0f;

	public const float TurnStartWaitAfterCamera = 0.5f;

	public const float SubstituteBefore = 0.3f;

	public const float SubstituteWait = 1.5f;

	public const float CastSkillWait = 0.5f;

	public static readonly Vector3 DialogWorldOffset = new Vector3(0f, 0.8f, 0f);

	public static readonly Vector2 DialogSceneOffset = new Vector2(150f, 0f);

	public static bool CrossShoulder = false;

	public const float CameraRotFollow = 0.01f;

	public const float CameraDragRateX = 0.7f;

	public const float CameraDragRateY = -0.2f;

	public const float CameraDragRangeMin = 30f;

	public const float CameraDragRangeMax = 30f;

	public const float CameraDragRangeYMin = 90f;

	public const float CameraDragRangeYMax = 150f;

	public const float AccSpeed = 1.5f;

	public const float BattleEndShowTimeScale = 0.2f;

	public const float BattleEndShowWaitTime = 5f;

	public const float BubbleDuration = 3f;

	public const string CameraShakeHit1 = "Res/16_ScriptableConfig/Battle/CameraShake/BattleHit_1.asset";

	public const string CameraShakeHit2 = "Res/16_ScriptableConfig/Battle/CameraShake/BattleHit_1.asset";

	public const float CameraShakeHitDuration = 0.5f;

	public const float SkillSceneExposureValue = -2f;

	public const float BattleStartMonsterTime = 2f;

	public const float BattleStartHeroTime = 3.5f;

	public const int BattleSkillHitAudio = 0;

	public const float SkillFovMin = 60f;

	public const float SkillFovMax = 90f;

	public const float SkillFovRate = 10f;

	public const float SkillCameraMoveMin = 30f;

	public const float NervousTurnHpRate = 0.5f;

	public const float NervousTurnBackHpRate = 0.6f;

	public const int CureEffectDummy = 100;

	public const string CureEffect = "FX_Hit_Zhiliao";
}
