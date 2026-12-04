using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class WeaponUtil
{
	public static bool HasAddition(Entity weaponEntity, EWeaponAdditionFireLogicType additionFireLogicType)
	{
		if (weaponEntity == null)
		{
			return false;
		}
		WeaponParamLocalComponent component = weaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component == null)
		{
			return false;
		}
		for (int i = 0; i < component.AllAdditionFireLogics.Count; i++)
		{
			if (component.AllAdditionFireLogics[i].AdditionFireLogicType == additionFireLogicType)
			{
				return true;
			}
		}
		return false;
	}

	public static bool EntityIsWeapon(Entity entity)
	{
		return entity?.HasComponent<WeaponTagComponent, Game>() ?? false;
	}

	public static bool HasVFXTriggerFireKilledDeadAsset1P(World world, Entity weaponEntity)
	{
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponEntity);
		if (weaponPersistenceConfigData == null)
		{
			return false;
		}
		return weaponPersistenceConfigData.VFXTriggerFireKilledDeadAsset1P != 0;
	}

	public static uint GetWeaponId(Entity weaponEntity)
	{
		return weaponEntity.GetComponent<WeaponTagComponent>().WeaponId;
	}

	public static uint GetFireIndex(Entity weaponEntity)
	{
		return weaponEntity.GetComponent<ClipDataComponent, Game>().FireIndex_V2;
	}

	public static float3 GetFireSocketPosition(World world, uint entityId, LRWeaponType lrWeaponType)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return float3.zero;
		}
		if (world.IsRunningClient() && PawnUtil.IsRole(entity))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			if (currentWeaponEntity == null)
			{
				return float3.zero;
			}
			return world.GetEntityActor<IWeaponActor>(currentWeaponEntity).GetMuzzleFlashSocketPosition(lrWeaponType);
		}
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		ref float y = ref logicPosition.y;
		float num = y;
		IColliderDetail obj = entity.GetEntityActor<IEntityActor>() as IColliderDetail;
		y = num + ((obj != null) ? (obj.GetHeight() * 0.75f) : 1f);
		return logicPosition;
	}

	public static LRWeaponType GetIsLeftWeaponFire(World attachedWorld, Entity weaponEntity)
	{
		if (weaponEntity == null || attachedWorld == null)
		{
			return LRWeaponType.RightWeapon;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, weaponEntity);
		if (weaponPersistenceConfigData == null)
		{
			return LRWeaponType.RightWeapon;
		}
		if (!weaponPersistenceConfigData.IsDual)
		{
			return LRWeaponType.RightWeapon;
		}
		if ((int)weaponEntity.GetComponent<WeaponFireStateComponent>().m_FireCountPersist % 2 == 0 == (weaponPersistenceConfigData.DualWeaponAlternatingFirePriority != 0))
		{
			return LRWeaponType.RightWeapon;
		}
		return LRWeaponType.LeftWeapon;
	}

	public static void GetFireSocketTransformInfo(World world, uint entityId, out float3 pos, out float3 forward, out float3 up, out float3 endPos)
	{
		pos = float3.zero;
		forward = float3.zero;
		up = float3.zero;
		endPos = float3.zero;
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return;
		}
		if (world.IsRunningClient() && PawnUtil.IsRole(entity))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			if (currentWeaponEntity != null && currentWeaponEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorWeapon combatActorWeapon)
			{
				IWeaponActor entityActor = world.GetEntityActor<IWeaponActor>(currentWeaponEntity);
				if (entityActor != null)
				{
					pos = CameraUtil.GetStartPositionForFiringTrace(world, combatActorWeapon, isFromMuzzleSocket: true, isSimulate: false);
					GetWeaponMuzzleDirection(world, entity, pos, out forward, out endPos);
					forward = math.normalize(forward);
					LRWeaponType isLeftWeaponFire = GetIsLeftWeaponFire(world, currentWeaponEntity);
					up = entityActor.GetMuzzleFlashSocketUpVector(isLeftWeaponFire);
				}
			}
			return;
		}
		CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
		if (combatActor != null)
		{
			pos = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			ref float y = ref pos.y;
			float num = y;
			IColliderDetail obj = entity.GetEntityActor<IEntityActor>() as IColliderDetail;
			y = num + ((obj != null) ? (obj.GetHeight() * 0.75f) : 1f);
			forward = combatActor.GetLogicForwardVector();
			up = combatActor.GetLogicUpVector();
			if (!math.isnan(pos.x) && !math.isnan(pos.y))
			{
				math.isnan(pos.z);
			}
			endPos = pos + forward * 200f;
			List<uint> list = CollectionPool<List<uint>, uint>.Get();
			list.Add(entityId);
			ImpactInfo impactInfo = new ImpactInfo();
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, entity);
			bool flag = world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheckWithIgnore(world, pos, endPos, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)teamGroupId), ref impactInfo, list);
			CollectionPool<List<uint>, uint>.Release(list);
			if (flag)
			{
				endPos = impactInfo.HitLocation;
			}
		}
	}

	private static bool GetValidFireDirection(World world, Entity roleEntity, out float3 direction, out float3 endPosition)
	{
		RoleFireForwardComponent component = roleEntity.GetComponent<RoleFireForwardComponent>();
		if (component == null)
		{
			direction = float3.zero;
			endPosition = float3.zero;
			return false;
		}
		if ((float)(world.CommandFrame - component.LastFireDirectionFrame) > 30f)
		{
			direction = float3.zero;
			endPosition = float3.zero;
			return false;
		}
		direction = component.LastFireDirection;
		endPosition = component.EndPosition;
		return true;
	}

	public static void SetValidFireDirection(World world, Entity wpEntity, Entity ownerEntity, float3 direction, float3 endPos)
	{
		RoleFireForwardComponent component = ownerEntity.GetComponent<RoleFireForwardComponent>();
		if (component != null)
		{
			component.LastFireDirection = direction;
			component.EndPosition = endPos;
			component.LastFireDirectionFrame = world.CommandFrame;
		}
	}

	private static void GetWeaponMuzzleDirection(World world, Entity roleEntity, float3 startPosition, out float3 direction, out float3 endPosition)
	{
		endPosition = float3.zero;
		direction = float3.forward;
		if (roleEntity == null)
		{
			return;
		}
		if (GetWeaponSmartMuzzleDirection(world, startPosition, out var resultDirection, out var endPosition2))
		{
			direction = resultDirection;
			endPosition = endPosition2;
		}
		else
		{
			if (GetValidFireDirection(world, roleEntity, out direction, out endPosition))
			{
				return;
			}
			CombatActor baseCombatActor = roleEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor;
			direction = baseCombatActor.GetLogicForwardVector();
			if (roleEntity.GetComponent<PlayerAimViewComponent, Game>() != null)
			{
				uint teamGroupId = TeamUtils.GetTeamGroupId(world, roleEntity);
				IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
				float3 float5 = startPosition;
				float3 float6 = startPosition + direction * 200f;
				if (world.IsRunningClient())
				{
					float3 worldCameraForward = CameraUtil.GetWorldCameraForward(world);
					float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(world);
					float5 = worldCameraPosition + worldCameraForward * 0.05f;
					float6 = worldCameraPosition + worldCameraForward * 200f;
				}
				ImpactInfo impactInfo = new ImpactInfo();
				List<uint> list = CollectionPool<List<uint>, uint>.Get();
				list.Add(roleEntity.ID);
				bool flag = service.SingleLineCheckWithIgnore(world, float5, float6, PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)teamGroupId), ref impactInfo, list);
				CollectionPool<List<uint>, uint>.Release(list);
				float3 float7 = ((!flag) ? float6 : impactInfo.HitLocation);
				float3 x = float7 - float5;
				x = math.normalize(x);
				direction = x;
				endPosition = float7;
			}
		}
	}

	private static bool GetWeaponSmartMuzzleDirection(World world, float3 startPosition, out float3 resultDirection, out float3 endPosition)
	{
		resultDirection = float3.forward;
		endPosition = float3.zero;
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		if (!singletonComponent.SmartAimActive_Internal)
		{
			return false;
		}
		if (singletonComponent.MostImportantTarget == 0)
		{
			return false;
		}
		Entity entity = world.GetEntity(singletonComponent.MostImportantTarget);
		if (entity == null)
		{
			return false;
		}
		endPosition = AimHelperSystemUtil.ClientGetAimHelperCenter(entity);
		resultDirection = math.normalize(endPosition - startPosition);
		return true;
	}

	public static float GetDebugWeaponReloadTime(World world, Entity weaponEntity)
	{
		if (!(((((weaponEntity != null) ? weaponEntity.GetComponent<WeaponFSMComponent>() : null)?.FSMInstance)?.GetLayerFsm(EWeaponLayer.BaseLayer))?.TryGetState(7) is WeaponReloadState_Base weaponReloadState_Base))
		{
			return 0f;
		}
		return weaponReloadState_Base.GetDebugReloadTime();
	}

	public static ushort GetFinalMaxClipAmmo(World world, Entity wpEntity, Entity ownerEntity, float baseValue)
	{
		FireMode fireMode = FireMode.First;
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, wpEntity, fireMode);
		float num = 1f;
		if (ownerEntity != null)
		{
			num = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.ClipAmmoCountRate);
		}
		int clipAmmoCount = weaponFireLogicValue.ClipAmmoCount;
		int num2 = 0;
		RoleGrade roleGrade = GetRoleGrade(world, ownerEntity);
		if (roleGrade != null)
		{
			num2 = roleGrade.ClipAmmoCountRate;
		}
		return (ushort)((float)math.max(0, clipAmmoCount + num2) * num);
	}

	public static RoleGrade GetRoleGrade(World world, Entity roleEntity)
	{
		if (roleEntity == null)
		{
			return null;
		}
		RoleAvatarInfoComponent component = roleEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null)
		{
			return null;
		}
		if (component.mRoleGrade != null)
		{
			return component.mRoleGrade;
		}
		uint playerRoleId = component.m_PlayerRoleId;
		int level = component.level;
		RoleGrade roleGrade = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleGrade.Get((int)playerRoleId, level);
		if (roleGrade != null)
		{
			component.mRoleGrade = roleGrade;
		}
		return roleGrade;
	}

	public static ushort GetFinalClipMaxCarriedAmmo(World world, Entity wpEntity, Entity ownerEntity, float baseValue)
	{
		ushort num = (ushort)baseValue;
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.ClipMaxCarriedAmmoCountRate);
		return (ushort)((float)(int)num * finalPropertyValue);
	}

	public static ushort GetFinalInitCarriedAmmo(World world, Entity wpEntity, Entity ownerEntity, uint weaponId, int baseValue)
	{
		return (ushort)baseValue;
	}

	public static float GetFinalFireInterval(World world, Entity ownerEntity, Entity wpEntity)
	{
		if (ownerEntity == null || wpEntity == null)
		{
			return 0f;
		}
		return WeaponStateUtil.GetWeaponActiveBaseState(wpEntity)?.GetFireInterval(world) ?? 0f;
	}

	public static float GetFinalFireInterval(World world, Entity ownerEntity, Entity wpEntity, float baseValue)
	{
		float num = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.FireRateRate);
		if (num == 0f)
		{
			num = 1f;
		}
		return baseValue / num;
	}

	public static float GetEquipTime(World world, Entity ownerEntity, Entity wpEntity, float baseValue)
	{
		return baseValue;
	}

	public static float GetPunchAngleZoomFactorX(World world, Entity wpEntity, float baseValue)
	{
		float num = 0f;
		return baseValue * math.clamp(1f - num, 0f, 1f);
	}

	public static float GetFinalPunchAngleZoomFactor(World world, Entity ownerEntity, float baseValue)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.PunchAngleZoomFactorRate);
		return baseValue * finalPropertyValue;
	}

	public static float GetSpread(World world, Entity ownerEntity, float baseValue)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.SpreadRate);
		return baseValue * finalPropertyValue;
	}

	public static float2 GetFinalOffsetAngle(World world, Entity ownerEntity, float2 baseValue)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.OffsetAngleRate);
		return baseValue * finalPropertyValue;
	}

	public static float GetFinalReloadTimeAffectedByReloadSpeed(World world, Entity ownerEntity, float baseValue)
	{
		float finalReloadSpeed = GetFinalReloadSpeed(world, ownerEntity);
		return baseValue / finalReloadSpeed;
	}

	public static float GetFinalReloadSpeed(World world, Entity ownerEntity)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.ReloadSpeedRate);
		float num = 1f;
		RoleGrade roleGrade = GetRoleGrade(world, ownerEntity);
		if (roleGrade != null)
		{
			num = (float)roleGrade.ReloadSpeedRate * 0.001f;
		}
		float num2 = finalPropertyValue * num;
		if (num2 == 0f)
		{
			num2 = 1f;
		}
		return num2;
	}

	public static float GetReloadExecuteTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity, bool bEmptyReload)
	{
		float baseValue = (bEmptyReload ? weaponFireLogicData.FireLogicData.EmptyReloadTime : weaponFireLogicData.FireLogicData.ReloadTime);
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, baseValue);
	}

	public static float GetSgReloadThrowingShellWindowSkipFireTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReloadThrowingShellWindowSkipFireTime = weaponFireLogicData.FireLogicData.SGReloadThrowingShellWindowSkipFireTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReloadThrowingShellWindowSkipFireTime);
	}

	public static float GetSgReloadThrowingShellWindowTotalTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReloadThrowingShellWindowTotalTime = weaponFireLogicData.FireLogicData.SGReloadThrowingShellWindowTotalTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReloadThrowingShellWindowTotalTime);
	}

	public static float GetSgReloadThrowingShellWindowExecuteTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReloadThrowingShellWindowExecuteTime = weaponFireLogicData.FireLogicData.SGReloadThrowingShellWindowExecuteTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReloadThrowingShellWindowExecuteTime);
	}

	public static float GetSgTiltGunBodyTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGTiltGunBodyTime = weaponFireLogicData.FireLogicData.SGTiltGunBodyTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGTiltGunBodyTime);
	}

	public static float GetSgTiltGunBodyAndReloadTotalTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGTiltGunBodyAndReloadTotalTime = weaponFireLogicData.FireLogicData.SGTiltGunBodyAndReloadTotalTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGTiltGunBodyAndReloadTotalTime);
	}

	public static float GetSgTiltGunBodyAndReloadExecuteTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGTiltGunBodyAndReloadExecuteTime = weaponFireLogicData.FireLogicData.SGTiltGunBodyAndReloadExecuteTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGTiltGunBodyAndReloadExecuteTime);
	}

	public static float GetSgReloadMagazineOneLoopTotalTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReloadMagazineOneLoopTotalTime = weaponFireLogicData.FireLogicData.SGReloadMagazineOneLoopTotalTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReloadMagazineOneLoopTotalTime);
	}

	public static float GetSgReloadMagazineOneLoopExecuteTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReloadMagazineOneLoopExecuteTime = weaponFireLogicData.FireLogicData.SGReloadMagazineOneLoopExecuteTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReloadMagazineOneLoopExecuteTime);
	}

	public static float GetSgReturnNormalTime(World world, WeaponFireLogicData weaponFireLogicData, Entity ownerEntity)
	{
		float sGReturnNormalTime = weaponFireLogicData.FireLogicData.SGReturnNormalTime;
		return GetFinalReloadTimeAffectedByReloadSpeed(world, ownerEntity, sGReturnNormalTime);
	}

	public static bool GetCanTacticalReload(World world, Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return false;
		}
		FireMode currentFireMode = wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		return GetCanTacticalReload(WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, currentFireMode).FireLogicData);
	}

	public static bool GetCanTacticalReload(BaseFireLogicConfigData baseFireLogicConfigData)
	{
		return baseFireLogicConfigData.CanTacticalReload;
	}

	public static ushort GetShootBulletNum(World world, Entity wpEntity, Entity ownerEntity, FireMode fireMode)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		ushort num = (ushort)WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, fireMode).FireLogicData.ShotCost;
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.ShotCostRate);
		return (ushort)((float)(int)num * finalPropertyValue);
	}

	public static float GetDamageArmorScale(World world, uint weaponId, uint roleEntityId, List<BDRaisePropertyValue> CollectBDRaising = null, GamePlayTagContainerCfg gamePlayTagContainer = null)
	{
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, FireMode.First);
		if (weaponFireLogicValue == null)
		{
			return 1f;
		}
		float damageArmorScale = weaponFireLogicValue.DamageArmorScale;
		damageArmorScale = PropertyUtils.ApplyPropertyModifier(world, EPropertyEnum.BuffArmorDamageRate, damageArmorScale, roleEntityId, gamePlayTagContainer);
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntityId, EPropertyEnum.WeaponArmorDamageRate, null, CollectBDRaising);
		float num = 1f;
		Entity entity = world.GetEntity(roleEntityId);
		if (entity != null)
		{
			RoleGrade roleGrade = GetRoleGrade(world, entity);
			if (roleGrade != null)
			{
				num = (float)roleGrade.WeaponArmorDamageRate / 1000f;
			}
		}
		if (CollectBDRaising != null)
		{
			foreach (BDRaisePropertyValue item in CollectBDRaising)
			{
				item.Value *= damageArmorScale * num;
			}
		}
		return damageArmorScale * finalPropertyValue * num;
	}

	public static float GetDamageArmorScale(World world, Entity wpEntity, uint roleEntityId, List<BDRaisePropertyValue> CollectBDRaising = null, GamePlayTagContainerCfg gamePlayTagContainer = null)
	{
		if (wpEntity == null)
		{
			return 1f;
		}
		if (world == null)
		{
			return 1f;
		}
		WeaponTagComponent component = wpEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return 1f;
		}
		uint weaponId = component.WeaponId;
		return GetDamageArmorScale(world, weaponId, roleEntityId, CollectBDRaising, gamePlayTagContainer);
	}

	public static bool IsWeaponEntity(World world, Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return false;
		}
		return wpEntity.GetComponent<WeaponTagComponent, Game>() != null;
	}

	public static float GetDamageWeaknessScale(World world, uint weaponId, uint roleEntityId, List<BDRaisePropertyValue> CollectBDRaising = null, GamePlayTagContainerCfg gamePlayTagContainer = null)
	{
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, FireMode.First);
		if (weaponFireLogicValue == null)
		{
			return 1f;
		}
		float damageWeaknessScale = weaponFireLogicValue.DamageWeaknessScale;
		damageWeaknessScale = PropertyUtils.ApplyPropertyModifier(world, EPropertyEnum.BuffArmorDamageRate, damageWeaknessScale, roleEntityId, gamePlayTagContainer);
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntityId, EPropertyEnum.WeaponWeaknessDamageRate, null, CollectBDRaising);
		float num = 1f;
		Entity entity = world.GetEntity(roleEntityId);
		if (entity != null)
		{
			RoleGrade roleGrade = GetRoleGrade(world, entity);
			if (roleGrade != null)
			{
				num = (float)roleGrade.WeaponWeaknessDamageRate / 1000f;
			}
		}
		if (CollectBDRaising != null)
		{
			foreach (BDRaisePropertyValue item in CollectBDRaising)
			{
				item.Value *= damageWeaknessScale * num;
			}
		}
		return damageWeaknessScale * finalPropertyValue * num;
	}

	public static float GetDamageWeaknessScale(World world, Entity wpEntity, uint roleEntityId, List<BDRaisePropertyValue> CollectBDRaising = null, GamePlayTagContainerCfg gamePlayTagContainer = null)
	{
		WeaponTagComponent weaponTagComponent = wpEntity?.GetComponent<WeaponTagComponent, Game>();
		if (weaponTagComponent == null)
		{
			return 1f;
		}
		uint weaponId = weaponTagComponent.WeaponId;
		return GetDamageWeaknessScale(world, weaponId, roleEntityId, CollectBDRaising, gamePlayTagContainer);
	}

	public static float GetFinalPenetrationMaterialValue(World world, Entity ownerEntity, Entity wpEntity, float baseValue)
	{
		float num = 0f;
		return baseValue * (1f + num);
	}

	public static bool CheckSwitchToReloadCondition(World world, Entity mWeaponEntity, BaseFireLogicComponent m_CurrentFireLogic)
	{
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, mWeaponEntity);
		FireMode fireMode = m_CurrentFireLogic.m_FireMode;
		if (weaponClipComponent.GetAmmoCount(fireMode) == 0 && weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) > 0)
		{
			return true;
		}
		return false;
	}
}
