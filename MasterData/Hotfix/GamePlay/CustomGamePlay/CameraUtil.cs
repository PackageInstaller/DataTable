#define LOG_WARNING
#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;
using cfg;
using cfg.GamePlay;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

public static class CameraUtil
{
	public struct RemoveCameraEffectInfo
	{
		public bool UseLayerToRemove;

		public CameraEffectLayer EffectLayer;

		public string EffectName;
	}

	public enum ELocomotionTarget
	{
		Idle,
		Walk,
		Sprint,
		Gallop
	}

	private const int DefaultCameraEffectId = 0;

	public static void PlayCameraAnimation(World world, CameraAnimSpawnParam param)
	{
		PlayCameraAnimation(world, param.GetBaseParam(world));
	}

	public static void StopCameraAnimation(World world, CameraAnimSpawnParam param)
	{
		StopCameraAnimation(world, param.GetBaseParam(world));
	}

	public static void PlayCameraAnimation(World world, BaseCameraAnimSpawnParam param)
	{
		GetCameraEntityActor(world).PlayCameraAnimation(param);
	}

	public static void StopCameraAnimation(World world, BaseCameraAnimSpawnParam param)
	{
		GetCameraEntityActor(world).StopCameraAnimation(param);
	}

	public static Transform CreateTimelineCamera(World world, CameraSpawnParam param, Entity entity = null, bool useCurrentPosition = false, bool useCurrentRotation = false)
	{
		param.PreProcessParam(world, entity, useCurrentPosition, useCurrentRotation);
		return GetCameraEntityActor(world).CreateTimelineCamera(param);
	}

	public static void DestroyTimelineCamera(World world, CameraSpawnParam param, Entity entity = null)
	{
		param.PreProcessParam(world, entity);
		GetCameraEntityActor(world).DestroyTimelineCamera(param);
	}

	public static uint GetCameraEntityId(World world)
	{
		return world.GetSingletonComponent<FastToolComponent>().CameraEntityId;
	}

	public static Entity GetCameraEntity(World world)
	{
		return world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
	}

	public static bool PlayerIsCameraOwnerEntity(World world, uint entityId)
	{
		Entity entity = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity == null)
		{
			return false;
		}
		ICameraActor entityActor = world.GetEntityActor<ICameraActor>(entity);
		if (entityActor != null && entityActor.TimeLineCameraIsPlaying())
		{
			return false;
		}
		Entity entity2 = world.GetEntity(entityId);
		if (entity2 == null)
		{
			return false;
		}
		Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity2);
		if (currentRoleEntity == null)
		{
			return false;
		}
		return entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId == currentRoleEntity.ID;
	}

	public static bool IsCameraOwnerEntity(World world, uint entityId)
	{
		Entity entity = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity != null)
		{
			return entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId == entityId;
		}
		return false;
	}

	public static float3 UpdateLogicRotation(World world, Entity localPawnEntity, Vector3 cameraPos)
	{
		PlayerAimViewComponent component = localPawnEntity.GetComponent<PlayerAimViewComponent, Game>();
		float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(world, localPawnEntity);
		Vector3 vector = (component.RelativeCameraAimPoint + pawnAvatarPosition).ToVector3() - cameraPos;
		Quaternion q = component.LogicAimRotation.ToQuaternion();
		float num = 0.0001f;
		if (vector.magnitude > num)
		{
			q = ((!(Vector3.Cross(vector.normalized, Vector3.up).magnitude < num)) ? Quaternion.LookRotation(vector, Vector3.up) : Quaternion.FromToRotation(Vector3.forward, vector));
		}
		component.LogicAimRotation = math.degrees(q.ToQuaternion().ToEular());
		localPawnEntity.ModifyComponent<PlayerAimViewComponent, Game>(1);
		return component.LogicAimRotation;
	}

	public static void GetAimPoint(World world, Entity entity, float2 clampDistance, int CameraTraceFlag, float3 cameraPos, ref ImpactInfo _impactInfo)
	{
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
		Vector3 vector = component.LogicAimRotation.ToQuaternion() * Vector3.forward;
		float3 startTrace = cameraPos + (vector * clampDistance.x).ToFloat3();
		float3 float5 = cameraPos + (vector * clampDistance.y).ToFloat3();
		float3 float6 = ((!service.SingleLineCheck(world, startTrace, float5, CameraTraceFlag, ref _impactInfo)) ? float5 : _impactInfo.HitLocation);
		float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(world, entity);
		component.RelativeCameraAimPoint = float6 - pawnAvatarPosition;
	}

	public static void SetRelativeKeepAimAtPosition(World world, Entity localRoleEntity, float3 targetCenterPos)
	{
		PlayerAimViewComponent component = localRoleEntity.GetComponent<PlayerAimViewComponent, Game>();
		component.KeepAimAt = true;
		component.KeepAimAtPosition = targetCenterPos;
	}

	public static bool SetCameraOwnerEntity(World world, uint bindEntityId)
	{
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		Entity entity = world.GetEntity(singletonComponent.CameraEntityId);
		if (entity != null)
		{
			if (bindEntityId == 0)
			{
				Log.Warning($"[Camara][Role Entity]SetCameraOwnerEntity:{bindEntityId} == 0.Check Logic");
			}
			singletonComponent.CameraOwnerEntityId = bindEntityId;
			entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId = bindEntityId;
			entity.ModifyComponent<CameraInfoComponent>(1);
			return true;
		}
		return false;
	}

	public static uint GetCameraOwnerEntityID(World world)
	{
		return world.GetSingletonComponent<FastToolComponent>().CameraOwnerEntityId;
	}

	public static float3 GetStartPositionForFiringTrace(World world, CombatActorWeapon combatActorWeapon, bool isFromMuzzleSocket, bool isSimulate)
	{
		if (world.IsRunningDedicatedServer())
		{
			return GetServerSimulatedWorldCameraPosition(world, combatActorWeapon.WeaponOwnerEntity);
		}
		if (isFromMuzzleSocket | isSimulate)
		{
			Entity attachedEntity = combatActorWeapon.AttachedEntity;
			return combatActorWeapon.WeaponActor.GetMuzzleFlashSocketPosition(WeaponUtil.GetIsLeftWeaponFire(world, attachedEntity));
		}
		float3 worldCameraPosition = GetWorldCameraPosition(world);
		float3 worldCameraForward = GetWorldCameraForward(world);
		float3 logicPosition = combatActorWeapon.WeaponOwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		logicPosition.y += PawnUtil.GetPlayerStandHeight(world, combatActorWeapon.WeaponOwnerEntity);
		return PawnUtil.CalculateLocalRoleCamHitPoint(worldCameraPosition, worldCameraForward, logicPosition);
	}

	private static float3 GetServerSimulatedWorldCameraPosition(World world, Entity pawnEntity)
	{
		float3 logicPosition = pawnEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		logicPosition.y += PawnUtil.GetPlayerStandHeight(world, pawnEntity);
		return logicPosition;
	}

	public static float3 GetStartRotationAimingRayForFiringTrace(Entity ownerEntity)
	{
		return GetEntityAimRotation(ownerEntity);
	}

	public static quaternion GetStartRotationAimingRayForFiringTraceQua(Entity ownerEntity)
	{
		return GetPlayerLogicAimRotationQua(ownerEntity);
	}

	public static quaternion GetPlayerLogicAimRotationQua(Entity OwnerEntity)
	{
		return quaternion.Euler(math.radians(GetEntityAimRotation(OwnerEntity)));
	}

	public static float3 GetWeaponAdjustCameraRotation(World world, Entity ownerPawnEntity, float3 initialAimAngle, ref float curCrosshairScale)
	{
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(ownerPawnEntity, world);
		if (currentWeaponEntity != null)
		{
			BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(currentWeaponEntity);
			if (weaponCurrentFireLogic != null && weaponCurrentFireLogic.FireLogicType == EWeaponFireLogicType.Instant)
			{
				return GetInstantAdjustedCameraAim_Firing(world, ownerPawnEntity, currentWeaponEntity, weaponCurrentFireLogic as WeaponFireLogicInstantComponent, initialAimAngle, ref curCrosshairScale);
			}
			return initialAimAngle;
		}
		return initialAimAngle;
	}

	private static float3 GetInstantAdjustedCameraAim_Firing(World world, Entity ownerPawnEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float3 initialAimAngle, ref float curCrosshairScale)
	{
		if (fireLogic == null)
		{
			return initialAimAngle;
		}
		float3 result = initialAimAngle;
		if (!WeaponRecoilManager.GetOpenRecoilValue())
		{
			return result;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
		WeaponShareFireLogicLerpComponent component = ownerPawnEntity.GetComponent<WeaponShareFireLogicLerpComponent, Game>();
		if (wpEntity.IsAutonomousEntity(world))
		{
			result = CalculateCameraAimAngle(initialAimAngle, fireLogic.m_currRealShotFireAmount, weaponFireLogicValue.CrosshairMaxDistance, weaponFireLogicValue.RecycleRecoilIndex, ref component.m_lastLerpAimAngle, component.PunchAngle, ref curCrosshairScale);
		}
		return result;
	}

	private static float3 CalculateCameraAimAngle(float3 initialAimAngle, int realFireAmount, float limitDistance, int recycleIndex, ref float3 lastAngle, float3 punchAngle, ref float curCrosshairScale)
	{
		float3 zero = float3.zero;
		float num = 1f;
		curCrosshairScale = 0f;
		_ = 0;
		curCrosshairScale = num;
		zero.x = LimitPunchAngleScale(lastAngle.x, punchAngle.x * num, limitDistance);
		zero.y = LimitPunchAngleScale(lastAngle.y, punchAngle.y * num, limitDistance);
		zero.x = math.min(0f, zero.x);
		lastAngle.x = zero.x;
		lastAngle.y = zero.y;
		return zero + initialAimAngle;
	}

	private static float LimitPunchAngleScale(float oriAngle, float punchAngle, float limitNum = 1f)
	{
		oriAngle = ((!(math.abs(oriAngle - punchAngle) > limitNum)) ? punchAngle : ((!(oriAngle > punchAngle)) ? (oriAngle + limitNum) : (oriAngle + -1f * limitNum)));
		return oriAngle;
	}

	private static float3 GetEntityAimRotation(Entity entity)
	{
		float3 result = float3.zero;
		PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
		if (component != null)
		{
			result = component.LogicAimRotation;
		}
		return result;
	}

	public static Entity GetCameraViewTargetEntity(World world)
	{
		uint cameraEntityId = world.GetSingletonComponent<FastToolComponent>().CameraEntityId;
		Entity entity = world.GetEntity(cameraEntityId);
		if (entity == null)
		{
			return null;
		}
		CameraInfoComponent component = entity.GetComponent<CameraInfoComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return world.GetEntity(component.CurrentCameraOwnerEntityId);
	}

	public static uint GetCameraViewTargetEntityId(World world)
	{
		return (world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId)?.GetComponent<CameraInfoComponent, Game>())?.CurrentCameraOwnerEntityId ?? 0;
	}

	public static float3 GetWorldCameraPosition(World world)
	{
		ICameraActor cameraEntityActor = GetCameraEntityActor(world);
		if (cameraEntityActor != null)
		{
			return cameraEntityActor.GetWorldCameraPosition();
		}
		Log.Error("[GetWorldCameraPosition] ICameraBindProxy == null");
		return float3.zero;
	}

	public static float3 GetWorldCameraRotationEuler(World world)
	{
		ICameraActor cameraEntityActor = GetCameraEntityActor(world);
		if (cameraEntityActor != null)
		{
			return cameraEntityActor.GetWorldCameraRotationEuler();
		}
		Log.Error("[GetWorldCameraRotation] ICameraBindProxy == null");
		return float3.zero;
	}

	public static quaternion GetWorldCameraRotationQuat(World world)
	{
		ICameraActor cameraEntityActor = GetCameraEntityActor(world);
		if (cameraEntityActor != null)
		{
			return cameraEntityActor.GetWorldCameraRotationQuat();
		}
		Log.Error("[GetWorldCameraRotation] ICameraBindProxy == null");
		return quaternion.identity;
	}

	public static float3 GetWorldCameraForward(World world)
	{
		ICameraActor cameraEntityActor = GetCameraEntityActor(world);
		if (cameraEntityActor != null)
		{
			return cameraEntityActor.GetWorldCameraForward();
		}
		Log.Error("[GetWorldCameraRotation] ICameraBindProxy == null");
		return float3.zero;
	}

	public static void AddCameraEffect(Entity playerEntity, string effectName, float shakeScaleCurveX = 0f)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			Log.Error("[CameraUtil]Add NullOrEmpty CameraEffect!");
			return;
		}
		if (playerEntity == null)
		{
			Log.Error("[CameraUtil]playerEntity = null!");
			return;
		}
		CameraControllerComponent component = playerEntity.GetComponent<CameraControllerComponent, Game>();
		if (component != null)
		{
			component.NewCameraEffectList.Add(effectName);
			component.NewCameraEffectAttenuationCurveXList.Add(shakeScaleCurveX);
		}
	}

	public static void RemoveCameraEffect(Entity playerEntity, CameraEffectLayer effectLayer, string effectName)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			Log.Error("[CameraUtil]Add NullOrEmpty CameraEffect!");
			return;
		}
		if (playerEntity == null)
		{
			Log.Error("[CameraUtil]playerEntity = null!");
			return;
		}
		CameraControllerComponent component = playerEntity.GetComponent<CameraControllerComponent, Game>();
		RemoveCameraEffectInfo item = new RemoveCameraEffectInfo
		{
			UseLayerToRemove = true,
			EffectLayer = effectLayer,
			EffectName = effectName
		};
		component.RemoveCameraEffectList.Add(item);
	}

	public static void RemoveCameraEffect(Entity playerEntity, string effectName)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			Log.Error("[CameraUtil]Add NullOrEmpty CameraEffect!");
			return;
		}
		if (playerEntity == null)
		{
			Log.Error("[CameraUtil]playerEntity = null!");
			return;
		}
		CameraControllerComponent component = playerEntity.GetComponent<CameraControllerComponent, Game>();
		RemoveCameraEffectInfo item = new RemoveCameraEffectInfo
		{
			UseLayerToRemove = false,
			EffectName = effectName
		};
		component.RemoveCameraEffectList.Add(item);
	}

	public static void ClearCameraEffect(Entity playerEntity)
	{
		if (playerEntity == null)
		{
			Log.Error("[CameraUtil]playerEntity = null!");
		}
		else
		{
			playerEntity.GetComponent<CameraControllerComponent, Game>()?.NewCameraEffectList.Clear();
		}
	}

	public static ICameraActor GetCameraEntityActor(World world)
	{
		Entity entity = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity == null)
		{
			Log.Error("[Camera Util]camera entity is null");
			return null;
		}
		return world.GetEntityActor<ICameraActor>(entity);
	}

	public static RoleCameraEffectConfig TryGetCameraEffectConfig(World world, Entity roleEntity)
	{
		if (roleEntity == null)
		{
			Log.Warning("[CameraUtil]playerEntity = null");
			return null;
		}
		RoleAvatarInfoComponent component = roleEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null)
		{
			Log.Warning($"[CameraUtil]Can't Find RoleAvatarInfoComponent,entityID{roleEntity.ID}");
			return null;
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		int playerRoleId = (int)component.m_PlayerRoleId;
		RoleCameraEffectConfig roleCameraEffectConfig = tables.TbRoleCameraEffectConfig.Get(playerRoleId);
		if (roleCameraEffectConfig == null)
		{
			roleCameraEffectConfig = tables.TbRoleCameraEffectConfig.Get(0);
		}
		return roleCameraEffectConfig;
	}

	public static void PostLandEvent(World world, uint entityId, EAirState landType, byte idleWalkSprintState, float landHeight)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			Log.Warning("[CameraUtil]playerEntity = null");
			return;
		}
		string effectName = "";
		RoleCameraEffectConfig roleCameraEffectConfig = TryGetCameraEffectConfig(world, entity);
		switch ((ELocomotionTarget)idleWalkSprintState)
		{
		case ELocomotionTarget.Idle:
			switch (landType)
			{
			case EAirState.Landing_Base:
				effectName = roleCameraEffectConfig.LandEffectAssetName;
				break;
			case EAirState.Landing_High:
				effectName = roleCameraEffectConfig.LandHighEffectAssetName;
				break;
			}
			break;
		case ELocomotionTarget.Walk:
			effectName = roleCameraEffectConfig.LandWalkEffectAssetName;
			break;
		case ELocomotionTarget.Sprint:
		case ELocomotionTarget.Gallop:
			effectName = roleCameraEffectConfig.LandSprintEffectAssetName;
			break;
		}
		AddCameraEffect(entity, effectName, landHeight);
	}

	public static void PostDashEvent(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			Log.Warning("[CameraUtil]playerEntity = null");
			return;
		}
		RoleCameraEffectConfig roleCameraEffectConfig = TryGetCameraEffectConfig(world, entity);
		AddCameraEffect(entity, roleCameraEffectConfig.DashEffectAssetName);
	}

	public static void PostJumpEvent(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			Log.Warning("[CameraUtil]playerEntity = null");
			return;
		}
		RoleCameraEffectConfig roleCameraEffectConfig = TryGetCameraEffectConfig(world, entity);
		AddCameraEffect(entity, roleCameraEffectConfig.JumpEffectAssetName);
	}
}
