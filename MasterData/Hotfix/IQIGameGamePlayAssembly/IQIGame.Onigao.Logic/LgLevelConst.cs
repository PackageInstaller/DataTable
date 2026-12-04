namespace IQIGame.Onigao.Logic;

public static class LgLevelConst
{
	public const byte FrameRate = 30;

	public static readonly float deltaTime = 1f / 30f;

	public const float AOIUpdateInterval = 1f;

	public const float MoveSyncInterval = 0.2f;

	public const float BehaviacUpdateInterval = 0.1f;

	public const int StateMechineUpdateFrameInterval = 3;

	public const float StateMachineUpdateInterval = 0.1f;

	public const int SamePositionSqrtRange = 400;

	public const int DefaultInteractRange = 101;

	public const int InteractMaxBoundsGap = 10;

	public const int FollowDistance = 100;

	public const int PursuitSetTargetInterval = 15;

	public const int EntitySpeed = 150;

	public const int AgentMaxAcceleration = 800;

	public const int DistanceUnitRatio = 100;

	public const int EntityFollowSpeed = 200;

	public const int TriggerRectYThreshold = 30;

	public const int ExitPhysicrValidSqrDistance = 40000;

	public const int HeroEntityRadius = 30;

	public const int HeroQuadQueryHalfSize = 600;

	public const int MaxSqrDistanceFromHeroWhenNpcNav = 250000;

	public const int NpcNavRestartTime = 2;

	public const int SqrMonsterPursueDistance = 250000;

	public const int MonsterAttackDuration = 30;

	public const int TeleportDisFromPortal = 50;

	public const int AOIRadius = 3000;

	private const int AOIRemoveRadius = 3600;

	public const int SqrAOIRadius = 9000000;

	public const int SqrAOIRemoveRadius = 12960000;

	public const int PursueOutOfRangeWaitFrame = 150;

	public const int FormationBenchIndexStart = 11;

	public const float PassiveChangeLeaderInvincibleSec = 1f;

	public const int PatrolRandomWaitMaxMilliSec = 3000;

	public const float MonsterWarnDelay = 1f;

	public const int MonsterReturnDelay = 45;

	public const float CFSMAttackDelay = 0.6f;

	public const float CFSMAlert2PatrolDelay = 1f;

	public const int MaxFloorHightDiff = 150;

	public const int PushEntityStep = 50;

	public const float NpcRecoverRotationDuration = 0.2f;

	public const int DefineCollideMonsterDistance = 35;

	public const int DroppedEntitySpeActionCid = 124;
}
