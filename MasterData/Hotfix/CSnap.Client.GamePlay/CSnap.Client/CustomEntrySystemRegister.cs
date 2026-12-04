using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;

namespace CSnap.Client;

public static class CustomEntrySystemRegister
{
	public static void RegisterUniversalSystem(SystemGroup systemGroup)
	{
		systemGroup.Add(new TimeScaleSystem());
		systemGroup.Add(new ProcessConfigInitSystem());
		systemGroup.Add(new TargetFilterInitSystem());
		systemGroup.Add(new ConditionInitialSystem());
		systemGroup.Add(new ClientGameLevelSystem());
		systemGroup.Add(new ClientGameModePVEClearSystem());
		systemGroup.Add(new RoleVisualReactiveSystem());
		systemGroup.Add(new BlipLifeSystem());
		systemGroup.Add(new GameModeBaseResetWeaponDataSystem_V2());
		systemGroup.Add(new GameModeBaseResetWeaponListSystem());
		systemGroup.Add(new LocalPlayerInputSystem());
		systemGroup.Add(new LocalPlayerVaultMoveSystem());
		systemGroup.Add(new PlayerWeaponFireInputSystem());
		systemGroup.Add(new PlayerAutoFireSystem());
		systemGroup.Add(new LocalPlayerTriggerAbilitySystem());
		systemGroup.Add(new AbilitySlotHandleSystem());
		systemGroup.Add(new AbilityManagerSystem());
		systemGroup.Add(new BuffManagerSystem());
		systemGroup.Add(new PassiveSkillManagerSystem());
		systemGroup.Add(new InstantFireManagerSystem());
		systemGroup.Add(new DetectedEnemyManagerSystem());
		systemGroup.Add(new LockOnManagerSystem());
		systemGroup.Add(new ClientLevelMissionSystem());
		systemGroup.Add(new InteractManagerSystem());
		systemGroup.Add(new BulletManagerSystem());
		systemGroup.Add(new LaserManagerSystem());
		systemGroup.Add(new ClientDropItemSystem());
		systemGroup.Add(new EntityCullingGroupSystem());
		systemGroup.Add(new ClientMovementSystem());
		systemGroup.Add(new ClientBindMoveSystem());
		systemGroup.Add(new TickAllEntityActorSystem());
		systemGroup.Add(new TimelineManagerSystem());
		systemGroup.Add(new DriftPlatformInterpolationSystem());
		systemGroup.Add(new InstantFireBulletEffectSystem());
		systemGroup.Add(new UpdateWeaponPunchAngleSystem());
		systemGroup.Add(new ClientPlayerAutoReloadSystem());
		systemGroup.Add(new ClientPlayerAimHelperSystem());
		systemGroup.Add(new ClientPlayerAutoAimSystem());
		systemGroup.Add(new PlayerAimAssistSystem_V2());
		systemGroup.Add(new ClientRolePresentationSystem());
		systemGroup.Add(new LocalPawnTSRotationSystem());
		systemGroup.Add(new LocalPlayerZoomSystem());
		systemGroup.Add(new ClientPlayerZoomCullingSystem());
		systemGroup.Add(new ClientUpdateAnimationSystem());
		systemGroup.Add(new ClientRagdollSystem());
		systemGroup.Add(new LerpTransformBulletDataSystem());
		systemGroup.Add(new LerpTransformAoeDataSystem());
		systemGroup.Add(new LerpTransformObstacleItemDataSystem());
		systemGroup.Add(new EntranceStageSystem());
		systemGroup.Add(new ClientPreAbilityTargetSystem());
		systemGroup.Add(new UpdateHudSystem());
		systemGroup.Add(new ClientCrosshairSystem());
		systemGroup.Add(new EnergyProgressManagerSystem());
		systemGroup.Add(new ClientOutlineUpdateSystem());
		systemGroup.Add(new ClientShowBuffInfoControllerSystem());
		systemGroup.Add(new MonsterAudioSystem());
		systemGroup.Add(new ClientUpdateCameraSystem());
	}
}
