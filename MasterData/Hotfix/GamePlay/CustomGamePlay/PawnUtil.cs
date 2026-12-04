#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

public class PawnUtil
{
	[Flags]
	public enum EWalkingAnimState
	{
		kWalkingNone = 1,
		kWalkingIdle = 2,
		kWalkingNormal = 4,
		kWalkingSilent = 8,
		kWalkingSprint = 0x10,
		kWalkingJumping = 0x20,
		kWalkingLand = 0x40,
		kWalkingCrouchDown = 0x80,
		kWalkingCrouched = 0x100,
		kWalkingCrouchUp = 0x200,
		kWalkingCrouchJump = 0x400,
		kBRFallDownDead = 0x800,
		kBRShortClimb = 0x1000,
		KBRSliding = 0x2000,
		kWalkingHitDown = 0x4000,
		kWalkingHitDowned = 0x8000,
		kWalkingHitDownUp = 0x10000,
		kIsSilentSpeedState = kWalkingSilent,
		kIsSprintSpeedState = kWalkingSprint,
		kIsMoveSpeedState = kWalkingIdle | kWalkingNormal | kWalkingSprint | kWalkingJumping | kWalkingLand | kWalkingCrouchDown | kWalkingCrouched | kWalkingCrouchUp | kBRShortClimb | KBRSliding | kWalkingHitDowned,
		kIsCanMoveState = kIsMoveSpeedState | kWalkingSilent,
		KIsCanHideChest = 0x1008
	}

	public const float UnCrouchedCapsuleHeight = 1.8f;

	public const float CrouchedCapsuleHeight = 1.4f;

	public const float CapsuleRadius = 0.4f;

	public const float StandHeight = 1.62f;

	public const float CrouchedHeight = 1.2f;

	public const float HitDownHeight = 0.8f;

	public static int defaultBulletId = 0;

	public static int gmSetBulletId = 0;

	public static float PosYFix = 0.5f;

	public const float CheckHeightDistance = 10000f;

	public static void CheckEntitySpecialMove(World world, Entity roleEntity, Entity weaponEntity, PlayerInputComponent playerInputComponent)
	{
		SpecialMoveComponent component = roleEntity.GetComponent<SpecialMoveComponent, Game>();
		bool flag = IsAbnormalState(world, roleEntity.ID) || !IsAlive(roleEntity);
		MovementFSMComponent component2 = roleEntity.GetComponent<MovementFSMComponent, Game>();
		bool flag2 = WeaponStateUtil.WeaponStateIsRaisingGun(weaponEntity);
		if (component2.AirState != EAirState.Jumping)
		{
			component.IsJump = !flag && playerInputComponent.IsStartJump;
		}
		component.IsAutoRun = playerInputComponent.IsAutoRun;
		if (component.IsAutoRunning)
		{
			if (component.IsAutoRun || !playerInputComponent.InputAxisMove.Equals(float2.zero))
			{
				component.IsAutoRunning = false;
				component.IsGallop = playerInputComponent.IsGallop;
			}
			else
			{
				component.IsGallop = true;
			}
		}
		else
		{
			component.IsAutoRunning = component.IsAutoRun;
			component.IsGallop = playerInputComponent.IsGallop;
		}
		component.IsGallop &= !flag2;
		if (component.IsGallop)
		{
			weaponEntity.GetComponent<WeaponFireStateComponent, Game>().m_IsAiming = false;
		}
		if (component.IsLAutoDash)
		{
			if (!playerInputComponent.InputAxisMove.Equals(float2.zero))
			{
				component.IsLAutoDash = false;
			}
		}
		else
		{
			component.IsLAutoDash = playerInputComponent.IsLAutoDash;
		}
		if (component.IsRAutoDash)
		{
			if (!playerInputComponent.InputAxisMove.Equals(float2.zero))
			{
				component.IsRAutoDash = false;
			}
		}
		else
		{
			component.IsRAutoDash = playerInputComponent.IsRAutoDash;
		}
	}

	public static bool ResetRoleEntityInput(Entity entity)
	{
		if (entity == null)
		{
			return false;
		}
		Log.Publish($"[LevelProcess]PawnUtil ResetRoleEntityInput entity : {entity.ID}");
		ResetComponent<PlayerAimViewComponent>(entity);
		ResetComponent<SpecialMoveComponent>(entity);
		PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
		TransformRotationComponent component2 = entity.GetComponent<TransformRotationComponent, Game>();
		if (component != null && component2 != null)
		{
			component.LogicAimRotation = component2.LogicRotation;
			entity.ModifyComponent<PlayerAimViewComponent, Game>(1);
		}
		return true;
	}

	public static bool ResetRoleEntity(World world, Entity entity)
	{
		if (entity == null)
		{
			return false;
		}
		Log.Publish($"[LevelProcess]PawnUtil ResetRoleEntity entity : {entity.ID}");
		MoveUtil.ChangeMoveState(world, entity, EMoveState.Idle);
		MoveUtil.ChangeMoveState(world, entity, EAdditiveMoveState.Idle);
		ResetRoleEntityInput(entity);
		ResetComponent<VelocityComponent>(entity);
		if (!world.IsRunningClient())
		{
			ChangeModelState(world, entity, 0);
		}
		if (world.IsRunningClient())
		{
			ResetComponent<AnimationDataComponent>(entity);
			if (entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy)
			{
				animatorProxy.ForceResetAnimation();
			}
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			PassiveSkillUtils.RemovePassiveSkillWhenRoundSwitch(world, entity.ID);
			AbilityUtils.RestoreAbilityStatusWhenRoundSwitch(world, entity.ID);
		}
		return true;
	}

	public static bool InterruptVoice(World world, Entity entity, IAudioService audioService = null)
	{
		if (world == null || entity == null)
		{
			return false;
		}
		if (audioService == null)
		{
			audioService = world.GetService<IAudioService>(EServiceType.AudioService);
		}
		if (audioService == null)
		{
			return false;
		}
		audioService.PostInterruptVoice(world, entity.ID);
		return true;
	}

	private static bool ResetComponent<T>(Entity entity) where T : BaseComponent
	{
		T component = entity.GetComponent<T, Game>();
		if (component == null)
		{
			return false;
		}
		component.OnReset();
		return true;
	}

	public static bool TrySwitchRole(World world, Entity playerEntity, SwitchRoleReliableMsg requestMsg)
	{
		if (!(playerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorPlayer combatActorPlayer))
		{
			return false;
		}
		if (!world.IsStandalone)
		{
			Entity currentRoleEntity = GetCurrentRoleEntity(world, playerEntity);
			if (currentRoleEntity == null)
			{
				return false;
			}
			if (!IsAlive(currentRoleEntity))
			{
				Log.Publish($"[Role Entity] TrySwitchRole failed. playerEntity:{playerEntity.ID} roleEntity:{currentRoleEntity.ID}. is dead");
				return false;
			}
			uint iD = currentRoleEntity.ID;
			Entity newRoleEntity = GetNewRoleEntity(world, playerEntity, requestMsg.RoleId);
			if (newRoleEntity == null)
			{
				return false;
			}
			if (newRoleEntity.HasTag(17) || GamePlayStaticUtils.GetFinalPropertyValue(world, newRoleEntity.ID, EPropertyEnum.Health) < 0.001f)
			{
				Log.Publish("[SwitchRole]NewRoleDead:" + requestMsg.RoleId);
				return false;
			}
			AbilityBase abilityBase = AbilityUtils.GetAbilitySlotAbility(world, newRoleEntity.ID, EAbilitySlotType.SwitchRole) as AbilityBase;
			bool flag = true;
			if (abilityBase != null)
			{
				flag = abilityBase.CheckCD(world) == EAbilityTriggerResult.SUCCESS;
				if (flag)
				{
					AbilityUtils.TryTriggerAbilitySlot(world, iD, EAbilitySlotType.SwitchRole, isIgnoreCd: false, fromPreInput: false, EAbilityActiveReason.AbilitySlotActive, EAbilityInputAction.OtherInvoke, isForce: true);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (combatActorPlayer != null)
		{
			combatActorPlayer.ServerProcessSwitchRolePawn(requestMsg.RoleId);
			Log.Publish($"[Role Entity] SeverProcessSwitchRoleReliableSystem,playerEntity:{playerEntity?.ID} ,roleID:{requestMsg.RoleId},RequestFrame:{requestMsg.RequestFrame},at CommandFrame:{world.CommandFrame}");
		}
		return true;
	}

	public static Entity GetCurrentRoleEntity(World world, Entity playerEntity)
	{
		uint currentRoleEntityId = playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId;
		return world.GetEntity(currentRoleEntityId);
	}

	private static Entity? GetNewRoleEntity(World world, Entity playerEntity, uint targetRoleId)
	{
		if (playerEntity == null)
		{
			return null;
		}
		if (playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>() == null)
		{
			return null;
		}
		foreach (uint roleEntityId in playerEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			Entity entity = world.GetEntity(roleEntityId);
			if (entity != null && entity.GetComponent<RoleAvatarInfoComponent, Game>().m_PlayerRoleId == targetRoleId)
			{
				return entity;
			}
		}
		return null;
	}

	private static Entity? GetRoleEntity(World world, Entity playerEntity, uint targetRoleId)
	{
		if (playerEntity == null)
		{
			return null;
		}
		if (playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>() == null)
		{
			return null;
		}
		uint currentRoleEntityId = playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId;
		return world.GetEntity(currentRoleEntityId);
	}

	public static float3 CalculateLocalRoleCamHitPoint(float3 camPos, float3 camDir, float3 rolePos)
	{
		float3 x = rolePos - camPos;
		float num = math.dot(camDir, camDir);
		if (num < 1E-06f)
		{
			return camPos;
		}
		float num2 = math.dot(x, camDir) / num;
		return camPos + camDir * num2;
	}

	public static float3 GetPawnAvatarPosition(World world, Entity entity)
	{
		float3 result = float3.zero;
		if (entity != null && entity.GetEntityActor<IEntityActor>() is ITransformView transformView)
		{
			result = transformView.GetAvatarPosition();
		}
		return result;
	}

	public static float3 GetPawnDesiredVelocity(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return float3.zero;
		}
		return pawnEntity.GetComponent<VelocityComponent, Game>()?.DesiredVelocity ?? float3.zero;
	}

	public static float3 GetPawnActualVelocity(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return float3.zero;
		}
		return pawnEntity.GetComponent<VelocityComponent, Game>()?.ActualVelocity ?? float3.zero;
	}

	public static bool IsSafe(Entity entity)
	{
		return entity?.HasTag(39) ?? false;
	}

	public static bool IsStun(Entity entity)
	{
		return entity.HasTag(38);
	}

	public static float GetSensitivityRatio(Entity pawnEntity, World world)
	{
		return 1f;
	}

	public static float GetPlayerStandHeight(World world, Entity playerEntity)
	{
		return 1.62f;
	}

	public static Entity GetLocalPlayerEntity(World world)
	{
		if (world == null || world.WorldState != EWorldState.Running)
		{
			return null;
		}
		if (world.IsRunningDedicatedServer())
		{
			return null;
		}
		return world.GetEntity(world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId);
	}

	public static Entity? LocalRoleEntity(World world)
	{
		if (world == null || world.WorldState != EWorldState.Running)
		{
			return null;
		}
		if (world.IsOBMode || world.IsRunningDedicatedServer())
		{
			return null;
		}
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (localRoleEntityId == 0)
		{
			return null;
		}
		return world.GetEntity(localRoleEntityId);
	}

	public static Entity? LocalPlayerEntity(World world)
	{
		if (world == null)
		{
			return null;
		}
		if (world.IsOBMode)
		{
			return null;
		}
		if (world.IsRunningDedicatedServer())
		{
			return null;
		}
		return world.GetEntity(world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId);
	}

	[Obsolete]
	private static Entity GetLocalRoleEntity(World world)
	{
		if (world == null || world.WorldState != EWorldState.Running)
		{
			return null;
		}
		if (world.IsOBMode || world.IsRunningDedicatedServer())
		{
			return null;
		}
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (localRoleEntityId == 0)
		{
			return null;
		}
		return world.GetEntity(localRoleEntityId);
	}

	public static uint GetLocalRoleEntityId(World world)
	{
		if (world == null || world.WorldState != EWorldState.Running)
		{
			return 0u;
		}
		if (world.IsOBMode || world.IsRunningDedicatedServer())
		{
			return 0u;
		}
		return world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
	}

	public static ReSpawnParam GetSpawnParamByMode(World world, Entity roleEntity)
	{
		if (roleEntity == null)
		{
			return new ReSpawnParam();
		}
		Entity entity = world.GetEntity(roleEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		SpawnPointConfigs originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<SpawnPointConfigs>(world, EModuleCfgType.Pawn);
		if (originalSceneConfig != null && originalSceneConfig.TryGetSpawnPointByMode(world, entity, out SingalPlayerConfig point))
		{
			float3 float5 = point.PlayerSpawnPoint.ToFloat3();
			float3 float6 = point.PlayerSpawnRotation.ToFloat3();
			float5.y += PosYFix;
			ReSpawnParam reSpawnParam = new ReSpawnParam();
			reSpawnParam.ReSpawnPos = float5;
			reSpawnParam.ReSpawnRot = float6;
			ReSpawnParam result = reSpawnParam;
			Log.Publish($"[LevelProcess][Respawn]: {roleEntity?.ID} RespawnPoint, playerSpawnPoint.PlayerSpawnPoint:{point.PlayerSpawnPoint}.ReSpawnPos:Y+{PosYFix} ={float5},ReSpawnRot:{float6},DebugInfo:{point.DebugInfo}");
			return result;
		}
		return new ReSpawnParam();
	}

	public static void CheckDamageInfoEffect(World world, int hitConfigIndex, ApplyDamageInfo damageInfo, uint optionalEntityReceiverId = 0u)
	{
		uint id = ((optionalEntityReceiverId != 0) ? optionalEntityReceiverId : damageInfo.TargetEntityID);
		HitEffectConfig hitEffectConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbHitEffectConfig.Get(hitConfigIndex);
		if (hitEffectConfig == null)
		{
			return;
		}
		if (damageInfo.DidBreakArmor)
		{
			Entity entity = world.GetEntity(id);
			if (entity != null && IsRole(entity))
			{
				PlayBreakArmorEffect(world, entity, hitEffectConfig);
			}
		}
		if (damageInfo.IsDamageKillEntity)
		{
			Entity entity2 = world.GetEntity(id);
			if (entity2 != null && IsRole(entity2))
			{
				PlayDeathEffect(world, entity2, damageInfo, hitEffectConfig);
			}
		}
	}

	private static void PlayHitEffect(World world, HitEffectConfig hitConfig, ApplyDamageInfo damageInfo, uint optionalEntityReceiverId = 0u)
	{
		if (hitConfig == null)
		{
			return;
		}
		uint optionalEntityReceiverId2 = ((optionalEntityReceiverId != 0) ? optionalEntityReceiverId : damageInfo.TargetEntityID);
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			int hitGroup = (int)applyPointDamageInfo.HitGroup;
			int tagFireColliderEffectIndex = HitTypeMask.GetTagFireColliderEffectIndex(damageInfo.HitTypeMask);
			int effectIndex = -1;
			int value5;
			int value6;
			int value7;
			int value8;
			if ((damageInfo.HitTypeMask & 0x800) != 0)
			{
				int value2;
				int value3;
				int value4;
				if (hitConfig.ArmorHitGroupEffect.TryGetValue(hitGroup, out var value))
				{
					effectIndex = value;
				}
				else if (hitConfig.ArmorHitTagMap.TryGetValue(tagFireColliderEffectIndex, out value2))
				{
					effectIndex = value2;
				}
				else if (hitConfig.ArmorHitGroupEffect.TryGetValue(0, out value3))
				{
					effectIndex = value3;
				}
				else if (hitConfig.ArmorHitTagMap.TryGetValue(0, out value4))
				{
					effectIndex = value4;
				}
			}
			else if (hitConfig.NoArmorHitGroupMap.TryGetValue(hitGroup, out value5))
			{
				effectIndex = value5;
			}
			else if (hitConfig.NoArmorHitTagMap.TryGetValue(tagFireColliderEffectIndex, out value6))
			{
				effectIndex = value6;
			}
			else if (hitConfig.NoArmorHitGroupMap.TryGetValue(0, out value7))
			{
				effectIndex = value7;
			}
			else if (hitConfig.ArmorHitTagMap.TryGetValue(0, out value8))
			{
				effectIndex = value8;
			}
			PlayHitEffect(world, effectIndex, applyPointDamageInfo.HitNormal, applyPointDamageInfo.HitPos, optionalEntityReceiverId2, "Foot", damageInfo.TargetEntityID);
		}
		else
		{
			if (!(damageInfo is ApplyRadialDamageInfo applyRadialDamageInfo))
			{
				return;
			}
			int tagFireColliderEffectIndex2 = HitTypeMask.GetTagFireColliderEffectIndex(damageInfo.HitTypeMask);
			int effectIndex2 = -1;
			int value12;
			int value13;
			int value14;
			if ((damageInfo.HitTypeMask & 0x800) != 0)
			{
				int value10;
				int value11;
				if (hitConfig.ArmorHitTagMap.TryGetValue(tagFireColliderEffectIndex2, out var value9))
				{
					effectIndex2 = value9;
				}
				else if (hitConfig.ArmorHitGroupEffect.TryGetValue(0, out value10))
				{
					effectIndex2 = value10;
				}
				else if (hitConfig.ArmorHitTagMap.TryGetValue(0, out value11))
				{
					effectIndex2 = value11;
				}
			}
			else if (hitConfig.NoArmorHitTagMap.TryGetValue(tagFireColliderEffectIndex2, out value12))
			{
				effectIndex2 = value12;
			}
			else if (hitConfig.NoArmorHitGroupMap.TryGetValue(0, out value13))
			{
				effectIndex2 = value13;
			}
			else if (hitConfig.NoArmorHitTagMap.TryGetValue(0, out value14))
			{
				effectIndex2 = value14;
			}
			PlayHitEffect(world, effectIndex2, applyRadialDamageInfo.RadialCenterPoint, applyRadialDamageInfo.HitPos, optionalEntityReceiverId2, "Foot", damageInfo.TargetEntityID);
		}
	}

	private static void PlayHitEffect(World world, int effectIndex, float3 hitNormal, float3 HitPos, uint optionalEntityReceiverId = 0u, string socketName = "", uint targetEntityId = 0u)
	{
		if (effectIndex < 0)
		{
			return;
		}
		long num = 0L;
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXIndexId = effectIndex;
		oneObject.Position = HitPos;
		oneObject.Rotation = quaternion.LookRotationSafe(hitNormal, float3.up);
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = optionalEntityReceiverId);
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Hit
		};
		if (!string.IsNullOrEmpty(socketName))
		{
			Entity entity = world.GetEntity(targetEntityId);
			if (entity != null)
			{
				IBasePawnActor entityActor = world.GetEntityActor<IBasePawnActor>(entity);
				if (entityActor != null)
				{
					num = entityActor.PlayHitEffect(oneObject);
				}
			}
		}
		if (num == 0L)
		{
			VFXUtils.SpawnAsyncVFX(world, oneObject);
		}
	}

	private static void PlayDeathEffect(World world, Entity entity, ApplyDamageInfo damageInfo, HitEffectConfig hitConfig)
	{
		if (hitConfig != null)
		{
			bool flag = CameraUtil.IsCameraOwnerEntity(world, entity.ID);
			bool flag2 = (damageInfo.HitTypeMask & 2) != 0;
			float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			float3 logicRotation = entity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 3u;
			if (flag2)
			{
				oneObject.VFXIndexId = (flag ? hitConfig.WeaknessDeathEffectIndex1P : hitConfig.WeaknessDeathEffectIndex3P);
			}
			else
			{
				oneObject.VFXIndexId = (flag ? hitConfig.DeathEffectIndex1P : hitConfig.DeathEffectIndex3P);
			}
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.Position = logicPosition;
			oneObject.Rotation = quaternion.Euler(logicRotation);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = entity.ID);
			oneObject.SocketName = hitConfig.ArmorEffectSocketName;
			VFXUtils.SpawnAsyncVFX(world, oneObject);
		}
	}

	private static void PlayBreakArmorEffect(World world, Entity entity, HitEffectConfig hitConfig)
	{
		if (hitConfig != null)
		{
			bool flag = CameraUtil.IsCameraOwnerEntity(world, entity.ID);
			float3 position = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			if (((entity != null) ? entity.GetEntityActor<IEntityActor>() : null) is ISocketActor socketActor && socketActor.TryGetSocketPosition(hitConfig.ArmorEffectSocketName, out var position2))
			{
				position = position2;
			}
			float3 logicRotation = entity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 3u;
			oneObject.VFXIndexId = (flag ? hitConfig.BreakArmorEffectIndex1P : hitConfig.BreakArmorEffectIndex3P);
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.Position = position;
			oneObject.Rotation = quaternion.Euler(logicRotation);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = entity.ID);
			VFXUtils.SpawnAsyncVFX(world, oneObject);
		}
	}

	public static void PlayHitEffect(World world, int hitConfigIndex, ApplyDamageInfo damageInfo, uint optionalEntityReceiverId = 0u)
	{
		uint num = ((optionalEntityReceiverId != 0) ? optionalEntityReceiverId : damageInfo.TargetEntityID);
		HitEffectConfig hitEffectConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbHitEffectConfig.Get(hitConfigIndex);
		if (hitEffectConfig != null && ShouldPlayEffect(world, world.GetEntity(num)))
		{
			PlayHitEffect(world, hitEffectConfig, damageInfo, num);
		}
	}

	public static bool IsAlive(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return false;
		}
		if (pawnEntity.HasTag(4))
		{
			return false;
		}
		if (!pawnEntity.HasTag(3))
		{
			if (!pawnEntity.HasTag(17))
			{
				return !pawnEntity.HasTag(18);
			}
			return false;
		}
		if (pawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			return combatActorPlayer.IsAlive();
		}
		return false;
	}

	public static bool IsAbnormalState(World world, uint pawnEntityID)
	{
		if (!EntityIsStun(world, pawnEntityID) && !EntityIsImprison(world, pawnEntityID))
		{
			return EntityIsFrozen(world, pawnEntityID);
		}
		return true;
	}

	public static bool EntityIsStun(World world, uint pawnEntityID)
	{
		return GamePlayStaticUtils.IsInStatusEffect(world, pawnEntityID, EStatusEffectType.Stun);
	}

	public static bool EntityIsImprison(World world, uint pawnEntityID)
	{
		return GamePlayStaticUtils.IsInStatusEffect(world, pawnEntityID, EStatusEffectType.Imprison);
	}

	public static bool EntityIsFrozen(World world, uint pawnEntityID)
	{
		return GamePlayStaticUtils.IsInStatusEffect(world, pawnEntityID, EStatusEffectType.Freeze);
	}

	public static bool IsDead(Entity pawnEntity)
	{
		return !IsAlive(pawnEntity);
	}

	public static int GetExp(Entity pawnEntity)
	{
		int result = 0;
		if (pawnEntity == null)
		{
			return result;
		}
		if (pawnEntity.HasTag(1003))
		{
			result = MonsterUtility.GetExp(pawnEntity);
		}
		return result;
	}

	public static bool IsRolePawn(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1001) ?? false;
	}

	public static bool IsPlayer(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return false;
		}
		if (pawnEntity.HasTag(3))
		{
			return !pawnEntity.HasTag(4);
		}
		return false;
	}

	public static bool IsOBPlayer(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(4) ?? false;
	}

	public static bool IsRole(Entity roleEntity)
	{
		return roleEntity?.HasTag(1001) ?? false;
	}

	public static bool IsMonster(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1003) ?? false;
	}

	public static bool IsSummoned(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1004) ?? false;
	}

	public static bool IsTurret(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1018) ?? false;
	}

	public static bool IsCar(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1025) ?? false;
	}

	public static bool IsSoldier(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1021) ?? false;
	}

	public static bool IsMinion(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1024) ?? false;
	}

	public static bool IsInteract(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1009) ?? false;
	}

	public static bool IsBot(Entity roleEntity)
	{
		return roleEntity?.HasTag(35) ?? false;
	}

	public static bool IsDriftPlatform(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1013) ?? false;
	}

	public static bool IsCompositeOrgan(Entity pawnEntity)
	{
		return pawnEntity?.HasTag(1019) ?? false;
	}

	public static int GetEntityTypeTag(Entity _entity)
	{
		if (IsRole(_entity))
		{
			return 1001;
		}
		if (IsTurret(_entity))
		{
			return 1018;
		}
		if (IsMonster(_entity))
		{
			return 1003;
		}
		if (IsSummoned(_entity))
		{
			return 1004;
		}
		if (_entity.HasTag(1007))
		{
			return 1007;
		}
		if (_entity.HasTag(1005))
		{
			return 1005;
		}
		if (_entity.HasTag(1006))
		{
			return 1006;
		}
		if (_entity.HasTag(1008))
		{
			return 1008;
		}
		if (_entity.HasTag(1009))
		{
			return 1009;
		}
		if (_entity.HasTag(1010))
		{
			return 1010;
		}
		if (_entity.HasTag(1011))
		{
			return 1011;
		}
		if (_entity.HasTag(1012))
		{
			return 1012;
		}
		if (_entity.HasTag(1013))
		{
			return 1013;
		}
		if (_entity.HasTag(1019))
		{
			return 1019;
		}
		if (IsRolePawn(_entity))
		{
			return 1001;
		}
		return -1;
	}

	public static bool CheckEntityType(Entity _entity, GameTagEnum _tag)
	{
		if (_entity != null)
		{
			return GetEntityTypeTag(_entity) == (int)_tag;
		}
		return false;
	}

	public static bool CheckEntityType(Entity _entity, GameTagEnumExtend _tag)
	{
		if (_entity != null)
		{
			return GetEntityTypeTag(_entity) == (int)_tag;
		}
		return false;
	}

	public static bool CheckEntityType(Entity _entity, int _tagInt)
	{
		if (_entity != null)
		{
			return GetEntityTypeTag(_entity) == _tagInt;
		}
		return false;
	}

	public static CombatActor GetCombatActor(Entity _entity)
	{
		if (_entity == null)
		{
			return null;
		}
		return _entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
	}

	public static T GetCombatActor<T>(Entity _entity) where T : CombatActor
	{
		if (_entity == null)
		{
			return null;
		}
		BaseCombatActorComponent component = _entity.GetComponent<BaseCombatActorComponent>();
		if (component == null || component.BaseCombatActor == null)
		{
			return null;
		}
		return component.BaseCombatActor as T;
	}

	public static void RoleSwitchPOIBefore(World _world)
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(1001);
		Entity[] entities = _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		for (int i = 0; i < entities.Length; i++)
		{
			if (entities[i].GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole)
			{
				combatActorRole.RoleSwitchPOIBefore();
			}
		}
		if (_world.IsRunningClient())
		{
			ChangeInputState(_world, enableInput: false);
		}
	}

	public static void RoleSwitchPOIOver(World _world)
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(1001);
		Entity[] entities = _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole)
			{
				combatActorRole.RoleSwitchPOIOver();
			}
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent>();
			if (component != null)
			{
				Log.Publish($"[LevelProcess]PawnUtil RoleSwitchPOIOver OnRespawn Entity : {entity.ID} IsAutoRun : {component.IsAutoRun} IsAutoRunning : {component.IsAutoRunning} IsLAutoDash : {component.IsLAutoDash} IsRAutoDash : {component.IsRAutoDash}");
			}
		}
		if (_world.IsRunningClient())
		{
			ChangeInputState(_world, enableInput: true);
		}
	}

	public static void RespawnOtherEntity(World world, uint RequestEntityID, uint RespawnEntityID, bool FreeRespawn, bool IsJumpPOI = false)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<RequestRespawnReliableMsg>.Index) is RequestRespawnReliableMsg requestRespawnReliableMsg)
		{
			requestRespawnReliableMsg.RequestFrame = world.CommandFrame;
			requestRespawnReliableMsg.RequestEntityID = RequestEntityID;
			requestRespawnReliableMsg.RespawnEntityID = RespawnEntityID;
			requestRespawnReliableMsg.FreeRespawn = FreeRespawn;
			requestRespawnReliableMsg.IsJumpPOI = IsJumpPOI;
			Log.Publish($"[Rescue]:RespawnOtherEntity:RequestEntityID:{requestRespawnReliableMsg.RequestEntityID},RespawnEntityID:{requestRespawnReliableMsg.RespawnEntityID},FreeRespawn:{requestRespawnReliableMsg.FreeRespawn}");
			ReliableEventUtil.ClientSendReliableEvent(world, requestRespawnReliableMsg);
		}
	}

	public static void GetRespawnPoint(World world, Entity entity, PendingRespawnComponent resComp)
	{
		Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		ERespawnType respawnType = resComp.RespawnType;
		SpawnPointConfigs originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<SpawnPointConfigs>(world, EModuleCfgType.Pawn);
		if (originalSceneConfig == null)
		{
			return;
		}
		if (respawnType == ERespawnType.InPosition)
		{
			SingalPlayerConfig inPositionRespawnData = GetInPositionRespawnData(world, entity);
			resComp.Position = inPositionRespawnData.PlayerSpawnPoint.ToFloat3();
			resComp.Rotation = inPositionRespawnData.PlayerSpawnRotation.ToFloat3();
			Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ,InPosition respawnPos:{inPositionRespawnData.PlayerSpawnPoint}");
		}
		else if (resComp.IsJumpPOIWithDead)
		{
			originalSceneConfig.TryGetResSpawnPointByMode(world, entity2, out SingalPlayerConfig point);
			resComp.Position = point.PlayerSpawnPoint.ToFloat3();
			resComp.Rotation = point.PlayerSpawnRotation.ToFloat3();
			Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ,isJumpPOIWithDead respawnPos:{point.PlayerSpawnPoint}");
		}
		else if (resComp.FromAutoRespawnHandler)
		{
			originalSceneConfig.TryGetResSpawnPointByMode(world, entity2, out SingalPlayerConfig point2);
			resComp.Position = point2.PlayerSpawnPoint.ToFloat3();
			resComp.Rotation = point2.PlayerSpawnRotation.ToFloat3();
			Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ,FromAutoRespawnHandler respawnPos:{point2.PlayerSpawnPoint}");
		}
		else if (resComp.FreeRespawn || entity.ID == resComp.RequestEntityID)
		{
			if (respawnType == ERespawnType.RankInCamp)
			{
				originalSceneConfig.TryGetResSpawnPointByMode(world, entity2, out SingalPlayerConfig point3);
				resComp.Position = point3.PlayerSpawnPoint.ToFloat3();
				resComp.Rotation = point3.PlayerSpawnRotation.ToFloat3();
				Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ,队友救援 || 自救 RankInCamp respawnPos:{point3.PlayerSpawnPoint}");
				return;
			}
			if (InPositionRespawn(world, entity, out var pos, out var rotation))
			{
				pos.y += PosYFix;
				resComp.Position = pos;
				resComp.Rotation = rotation;
				Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ,原地复活 NotRankInCamp respawnPos:{pos}");
			}
			else
			{
				originalSceneConfig.TryGetResSpawnPointByMode(world, entity2, out SingalPlayerConfig point4);
				resComp.Position = point4.PlayerSpawnPoint.ToFloat3();
				resComp.Rotation = point4.PlayerSpawnRotation.ToFloat3();
			}
			_ = resComp.FreeRespawn;
		}
		else
		{
			Entity entity3 = world.GetEntity(resComp.RequestEntityID);
			RespawnTeammateAtRescuerPosition(world, entity, entity3, out var pos2, out var rotation2);
			resComp.Position = pos2;
			resComp.Rotation = rotation2;
		}
	}

	public static void RespawnHandler(World world, Entity entity, Entity requestEntity, int respawnType, bool freeRespawn, int invincibleBuffId, int skillGroupId, bool autoRespawn = true, int beforeRespawnCurrency = 0, int afterRespawnCurrency = 0, bool isJumpPOIWithDead = false)
	{
		Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		world.IsKeyFrame = true;
		PendingRespawnComponent pendingRespawnComponent = entity.AddComponent<PendingRespawnComponent, Game>(1);
		Log.Publish($"[Respawn]: {entity.ID}Respawn Add PendingRespawnComponent!! commandFrame：{world.CommandFrame} ");
		pendingRespawnComponent.RespawnAtFrame = world.CommandFrame + 4;
		pendingRespawnComponent.AutoRespawn = autoRespawn;
		pendingRespawnComponent.BeforeRespawnCurrency = beforeRespawnCurrency;
		pendingRespawnComponent.AfterRespawnCurrency = afterRespawnCurrency;
		pendingRespawnComponent.RespawnAtFrame = world.CommandFrame + 4;
		pendingRespawnComponent.InvincibleBuffId = invincibleBuffId;
		pendingRespawnComponent.SkillID = skillGroupId;
		pendingRespawnComponent.RespawnType = (ERespawnType)respawnType;
		pendingRespawnComponent.FreeRespawn = freeRespawn;
		pendingRespawnComponent.IsJumpPOIWithDead = isJumpPOIWithDead;
		pendingRespawnComponent.RequestEntityID = requestEntity.ID;
		RescuePlayerEvent oneObject = CommonObjectPool.Instance().GetOneObject<RescuePlayerEvent>();
		oneObject.AtkerId = requestEntity.ID;
		oneObject.AtkedId = entity.ID;
		oneObject.RescueType = ERescueType.CoinHelp;
		GameStatisEventUtil.AddEvent(world, oneObject);
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth);
		GamePlayStaticUtils.GetOriginPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxArmor);
		float num = 1f;
		TbModeSceneConfig tbModeSceneConfig = service.GetTables().TbModeSceneConfig;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		if (freeRespawn)
		{
			if (tbModeSceneConfig.DataMap.ContainsKey((int)singletonComponent.GameMode) && tbModeSceneConfig.DataMap[(int)singletonComponent.GameMode].HpAfterSave > 0)
			{
				num = (float)tbModeSceneConfig.DataMap[(int)singletonComponent.GameMode].HpAfterSave / 100f;
			}
			pendingRespawnComponent.RespawnHp = (int)(finalPropertyValue * num);
			pendingRespawnComponent.RespawnArmor = 0;
		}
		else
		{
			pendingRespawnComponent.RespawnArmor = (int)finalPropertyValue2;
			if (!isJumpPOIWithDead)
			{
				PlayerRescueComponent component = entity2.GetComponent<PlayerRescueComponent, Game>();
				if (component != null)
				{
					component.SelfRescuedIconNum++;
				}
			}
			else
			{
				if (tbModeSceneConfig.DataMap.ContainsKey((int)singletonComponent.GameMode) && tbModeSceneConfig.DataMap[(int)singletonComponent.GameMode].RespawnHpAfterPoi > 0)
				{
					num = (float)tbModeSceneConfig.DataMap[(int)singletonComponent.GameMode].RespawnHpAfterPoi / 100f;
				}
				pendingRespawnComponent.RespawnHp = (int)(finalPropertyValue * num);
			}
		}
		entity.RemoveComponent<PlayerWaitRespawnComponent, Game>(1);
	}

	public static void CheckTeamSpawnStateDeathPos(World world, Entity deathEntity)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return;
		}
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData == null || curModeConfigData.RespawnType != 6)
		{
			return;
		}
		TeamSpawnStateComponent singletonComponent = world.GetSingletonComponent<TeamSpawnStateComponent>();
		TransformPositionComponent component = deathEntity.GetComponent<TransformPositionComponent, Game>();
		uint teamGroupId = TeamUtils.GetTeamGroupId(world, deathEntity);
		if (component != null)
		{
			float3 logicPosition = component.LogicPosition;
			if (singletonComponent.DeathPointDictionary.TryGetValue(teamGroupId, out TeamSpawnState value))
			{
				value.LastDeathPosition = logicPosition;
				return;
			}
			singletonComponent.DeathPointDictionary.Add(teamGroupId, new TeamSpawnState
			{
				LastDeathPosition = logicPosition
			});
		}
	}

	private static void RespawnTeammateAtRescuerPosition(World world, Entity resapwnEntity, Entity requestEntity, out float3 pos, out float3 rotation)
	{
		TransformPositionComponent component = requestEntity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component2 = requestEntity.GetComponent<TransformRotationComponent, Game>();
		if (world.GetService<INavMeshService>(EServiceType.ServiceExtend7).TryGetSpawnPoint(component.LogicPosition, out var spawnPoint))
		{
			pos = spawnPoint;
			rotation = component2.LogicRotation;
			return;
		}
		Entity entity = world.GetEntity(resapwnEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		SpawnPointConfigs originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<SpawnPointConfigs>(world, EModuleCfgType.Pawn);
		PlayerPropertyAvartarComponent component3 = entity.GetComponent<PlayerPropertyAvartarComponent>();
		uint groupId = component3.GroupId;
		int playerIndex = (int)component3.PlayerIndex;
		uint playerId = entity.GetComponent<PlayerIdComponent, Game>().PlayerId;
		if (originalSceneConfig != null && originalSceneConfig.TryGetSpawnPointByERespawnType(world, playerId, ERespawnType.RandomInCamp, groupId, playerIndex, out SingalPlayerConfig point))
		{
			pos = point.PlayerSpawnPoint.ToFloat3();
			rotation = point.PlayerSpawnRotation.ToFloat3();
		}
		else
		{
			pos = component.LogicPosition;
			rotation = component2.LogicRotation;
			pos.y += PosYFix;
		}
	}

	public static bool InPositionRespawn(World world, Entity resapwnEntity, out float3 pos, out float3 rotation)
	{
		TransformPositionComponent component = resapwnEntity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component2 = resapwnEntity.GetComponent<TransformRotationComponent, Game>();
		pos = component.LogicPosition;
		rotation = component2.LogicRotation;
		INavMeshService service = world.GetService<INavMeshService>("NavmeshService");
		if (service != null)
		{
			if (service.TryGetSpawnPoint(pos, out var spawnPoint))
			{
				pos = spawnPoint;
				return true;
			}
			return false;
		}
		return true;
	}

	public static SingalPlayerConfig GetInPositionRespawnData(World world, Entity entity)
	{
		InPositionRespawn(world, entity, out var pos, out var rotation);
		return new SingalPlayerConfig
		{
			PlayerSpawnPoint = new Seliz_float3(pos.x, pos.y, pos.z),
			PlayerSpawnRotation = new Seliz_float3(rotation.x, rotation.y, rotation.z)
		};
	}

	public static SingalPlayerConfig GetSpawnPointData(World world, Entity entity)
	{
		Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		SpawnPointConfigs originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<SpawnPointConfigs>(world, EModuleCfgType.Pawn);
		if (originalSceneConfig != null && originalSceneConfig.TryGetSpawnPointByMode(world, entity2, out SingalPlayerConfig point))
		{
			return point;
		}
		Log.Error($"[Respawn] Failed to get spawn info. Role Entity:{entity.ID}, Player Entity:{entity2.ID}");
		return null;
	}

	public static bool AutoRespawnHandler(World world, Entity entity, ERespawnType respawnType, float respawnSeconds, float deathCameraSeconds, int invincibleBuffId, int skillGroupId)
	{
		PendingRespawnComponent pendingRespawnComponent = entity.AddComponent<PendingRespawnComponent, Game>(1);
		pendingRespawnComponent.DeadCameraAtFrame = CalculateFrames(world, deathCameraSeconds);
		pendingRespawnComponent.KilledCommandFrame = world.CommandFrame;
		pendingRespawnComponent.RespawnAtFrame = CalculateFrames(world, respawnSeconds);
		pendingRespawnComponent.RespawnType = respawnType;
		pendingRespawnComponent.FromAutoRespawnHandler = true;
		pendingRespawnComponent.InvincibleBuffId = invincibleBuffId;
		pendingRespawnComponent.SkillID = skillGroupId;
		pendingRespawnComponent.AutoRespawn = true;
		pendingRespawnComponent.BeforeRespawnCurrency = GetEntityCurCurrencyNum(world, entity.ID);
		entity.ModifyComponent<PendingRespawnComponent, Game>(1);
		return true;
	}

	private static uint CalculateFrames(World world, float seconds)
	{
		return world.CommandFrame + (uint)math.ceil(seconds / world.ConstantCommandFrameInterval);
	}

	public static void TransferToSpawnPoint(World _world, uint _roleEntityId, uint _delayFrame)
	{
		if (LevelUtils.ChecKWorldValid(_world))
		{
			Entity entity = _world.GetEntity(_roleEntityId);
			TransferToSpawnPoint(_world, entity, _delayFrame);
		}
	}

	public static void TransferToSpawnPoint(World _world, Entity _transferEntity, uint _delayFrame)
	{
		if (_transferEntity != null)
		{
			ReSpawnParam spawnParamByMode = GetSpawnParamByMode(_world, _transferEntity);
			TransferToPosition(_world, _transferEntity, spawnParamByMode.ReSpawnPos, spawnParamByMode.ReSpawnRot, _delayFrame);
		}
	}

	public static void TransferToPosition(World _world, uint _roleEntityId, float3 _pos, float3 _euler, uint _delayFrame)
	{
		if (LevelUtils.ChecKWorldValid(_world))
		{
			Entity entity = _world.GetEntity(_roleEntityId);
			TransferToPosition(_world, entity, _pos, _euler, _delayFrame);
		}
	}

	public static void TransferToPosition(World _world, Entity _transferEntity, float3 _pos, float3 _euler, uint _delayFrame, int isNoUIType = 0)
	{
		if (LevelUtils.ChecKWorldValid(_world) && _transferEntity != null && (_world.IsRunningDedicatedServer() || _world.IsStandalone))
		{
			PendingTeleportComponent pendingTeleportComponent = _transferEntity.AddComponent<PendingTeleportComponent, Game>(1);
			pendingTeleportComponent.TeleportUIStartCommandFrame = _world.CommandFrame;
			pendingTeleportComponent.TeleportLogicPosStartCommandFrame = _world.CommandFrame + _delayFrame;
			pendingTeleportComponent.Position = _pos;
			pendingTeleportComponent.Rotation = _euler;
			pendingTeleportComponent.TeleportUITriggered = false;
			pendingTeleportComponent.TeleportLogicTriggered = false;
			pendingTeleportComponent.IsNoUIType = isNoUIType;
			_transferEntity.ModifyComponent<PendingTeleportComponent, Game>(1);
		}
	}

	public static void AddCurrency(World world, uint roleEntityID, int currencyNum)
	{
		Entity entity = world.GetEntity(roleEntityID);
		if (entity != null)
		{
			Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
			if (entity2 != null)
			{
				PlayerCurrencyComponent component = entity2.GetComponent<PlayerCurrencyComponent>();
				if (component != null)
				{
					component.LastAddCurrencyNum = currencyNum;
					component.TotalCurrencyNum += currencyNum;
				}
			}
			return;
		}
		List<Entity> allPlayerEntity = new List<Entity>();
		GamePlayStaticUtils.ServerGetAllPlayerEntity(world, ref allPlayerEntity);
		foreach (Entity item in allPlayerEntity)
		{
			PlayerCurrencyComponent component2 = item.GetComponent<PlayerCurrencyComponent>();
			if (component2 != null)
			{
				component2.LastAddCurrencyNum = currencyNum;
				component2.TotalCurrencyNum += currencyNum;
			}
		}
	}

	public static EWeaponMainStateType GetCurrentPlayerWeaponBaseStateType(World world)
	{
		Entity localRoleEntity = GetLocalRoleEntity(world);
		if (localRoleEntity == null)
		{
			return EWeaponMainStateType.WS_None;
		}
		if (localRoleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>() == null)
		{
			return EWeaponMainStateType.WS_None;
		}
		uint currentWeaponEntityId = localRoleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		Entity entity = world.GetEntity(currentWeaponEntityId);
		if (entity == null)
		{
			return EWeaponMainStateType.WS_None;
		}
		return WeaponStateUtil.GetWeaponBaseState(entity);
	}

	public static EWeaponUpperAdditiveStateType GetCurrentPlayerWeaponAdditiveStateType(World world)
	{
		Entity entity = LocalRoleEntity(world);
		if (entity == null)
		{
			return EWeaponUpperAdditiveStateType.None;
		}
		PlayerCurrentWeaponComponent component = entity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component == null)
		{
			return EWeaponUpperAdditiveStateType.None;
		}
		uint currentWeaponEntityId = component.CurrentWeaponEntityId;
		Entity entity2 = world.GetEntity(currentWeaponEntityId);
		if (entity2 == null)
		{
			return EWeaponUpperAdditiveStateType.None;
		}
		return WeaponStateUtil.GetWeaponUpperAdditiveState(entity2);
	}

	public static bool IsEntityRole(uint entityID)
	{
		return ((EntityIdentity)entityID).EntityType == 12;
	}

	public static bool IsEntityMonster(uint entityID)
	{
		if (((EntityIdentity)entityID).EntityType != 5)
		{
			return ((EntityIdentity)entityID).EntityType == 15;
		}
		return true;
	}

	public static bool IsEntityRoleMonster(uint entityID)
	{
		if (((EntityIdentity)entityID).EntityType != 12 && ((EntityIdentity)entityID).EntityType != 5)
		{
			return ((EntityIdentity)entityID).EntityType == 15;
		}
		return true;
	}

	public static Entity GetCurrentWeaponEntity(Entity roleEntity, World world, bool log = true)
	{
		Entity entity = null;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = roleEntity?.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (playerCurrentWeaponComponent != null)
		{
			return world.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
		}
		return null;
	}

	public static EWeaponMainStateType GetEntityWeaponState(Entity playerEntity, World world)
	{
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = playerEntity?.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity = world.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity != null)
			{
				return WeaponStateUtil.GetWeaponBaseState(entity);
			}
		}
		return EWeaponMainStateType.WS_None;
	}

	public static EMoveState GetEntityMoveState(Entity entity)
	{
		return (entity?.GetComponent<MovementFSMComponent, Game>())?.MoveState ?? EMoveState.Idle;
	}

	public static ESubMoveState GetEntitySubMoveState(Entity entity)
	{
		return (entity?.GetComponent<MovementFSMComponent, Game>())?.SubMoveState ?? ESubMoveState.None;
	}

	public static float3 GetControlRotationEulerAngles(Entity entity)
	{
		return (entity?.GetComponent<PlayerAimViewComponent, Game>())?.LogicAimRotation ?? float3.zero;
	}

	public static float3 GetCameraAimRotationEulerAngles(Entity entity)
	{
		if (entity == null)
		{
			return float3.zero;
		}
		PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
		if (component == null)
		{
			return float3.zero;
		}
		if (entity.IsLocalRoleEntity())
		{
			return component.CameraAimRotation;
		}
		return component.LogicAimRotation;
	}

	public static float GetEntityLandHeight(Entity entity)
	{
		return (entity?.GetComponent<MovementFSMComponent, Game>())?.LandHeight ?? 0f;
	}

	public static EAirState GetEntityAirState(Entity entity)
	{
		return (entity?.GetComponent<MovementFSMComponent, Game>())?.AirState ?? EAirState.Grounded;
	}

	public static bool GetEntityIsInAir(Entity entity)
	{
		return GetEntityAirState(entity) != EAirState.Grounded;
	}

	public static uint GetPlayerEntityIdByPlayerId(World world, ulong playerId)
	{
		return GameContextEntityIndicesExtensions.GetPawnEntityByPlayerId(world, playerId)?.ID ?? 0;
	}

	public static Entity GetPlayerEntityByRoleEntity(World world, Entity roleEntity)
	{
		return world.GetEntity(roleEntity.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId);
	}

	public static void OnEntityCreate(Entity _entity)
	{
		EntityInstanceComponent singletonComponent = (_entity.GetEntityWorld() as World).GetSingletonComponent<EntityInstanceComponent>();
		if (singletonComponent.AllEntityDic.ContainsKey(_entity.ID))
		{
			return;
		}
		int entityTypeTag = GetEntityTypeTag(_entity);
		if (-1 != entityTypeTag)
		{
			singletonComponent.AllEntityDic.Add(_entity.ID, _entity);
			if (!singletonComponent.TypeEntityDic.TryGetValue(entityTypeTag, out List<Entity> value))
			{
				value = new List<Entity>();
				singletonComponent.TypeEntityDic.Add(entityTypeTag, value);
			}
			value.Add(_entity);
		}
	}

	public static void OnEntityDead(Entity _entity)
	{
		if (_entity == null)
		{
			return;
		}
		EntityInstanceComponent singletonComponent = (_entity.GetEntityWorld() as World).GetSingletonComponent<EntityInstanceComponent>();
		uint iD = _entity.ID;
		singletonComponent.FrameDeadEntitySet.Add(iD);
		if (singletonComponent.AllEntityDic.ContainsKey(iD))
		{
			singletonComponent.AllEntityDic.Remove(iD);
			if (singletonComponent.TypeEntityDic.TryGetValue(GetEntityTypeTag(_entity), out List<Entity> value))
			{
				value.Remove(_entity);
			}
		}
	}

	public static void OnEntityDead(World _world, uint _entityId)
	{
		if (_world == null)
		{
			return;
		}
		EntityInstanceComponent singletonComponent = _world.GetSingletonComponent<EntityInstanceComponent>();
		singletonComponent.FrameDeadEntitySet.Add(_entityId);
		if (singletonComponent.AllEntityDic.ContainsKey(_entityId))
		{
			singletonComponent.AllEntityDic.Remove(_entityId);
			Entity entity = GetEntity(_world, _entityId);
			if (entity != null && singletonComponent.TypeEntityDic.TryGetValue(GetEntityTypeTag(entity), out List<Entity> value))
			{
				value.Remove(entity);
			}
		}
	}

	public static Entity GetEntity(World _world, uint _entityId)
	{
		if (_world == null)
		{
			return null;
		}
		if (_world.GetSingletonComponent<EntityInstanceComponent>().AllEntityDic.TryGetValue(_entityId, out Entity value))
		{
			return value;
		}
		return null;
	}

	public static List<Entity> GetTypeEntityList(World _world, GameTagEnumExtend _tag)
	{
		return GetTypeEntityList(_world, (int)_tag);
	}

	public static List<Entity> GetTypeEntityList(World _world, GameTagEnum _tag)
	{
		return GetTypeEntityList(_world, (int)_tag);
	}

	public static List<Entity> GetTypeEntityList(World _world, int _tagInt)
	{
		if (_world == null)
		{
			return null;
		}
		if (_world.GetSingletonComponent<EntityInstanceComponent>().TypeEntityDic.TryGetValue(_tagInt, out List<Entity> value))
		{
			return value;
		}
		return null;
	}

	public static int GetTypeEntityCount(World _world, GameTagEnumExtend _tag)
	{
		return GetTypeEntityCount(_world, (int)_tag);
	}

	public static int GetTypeEntityCount(World _world, GameTagEnum _tag)
	{
		return GetTypeEntityCount(_world, (int)_tag);
	}

	public static int GetTypeEntityCount(World _world, int _tagInt)
	{
		return GetTypeEntityList(_world, _tagInt)?.Count ?? 0;
	}

	public static void GetTeamEntityList()
	{
	}

	public static float GetRoleEntityHeight(Entity entity, World world)
	{
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		int environmentCheckAllFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		if (service.SingleLineCheck(world, logicPosition, float3.down, 10000f, environmentCheckAllFlag, ref impactInfo))
		{
			return impactInfo.Distance;
		}
		return 0f;
	}

	public static bool IsDisableInput(World world)
	{
		return world.GetSingletonComponent<GameStateComponent>().DisableInput != 0;
	}

	public static void ChangeInputState(World world, bool enableInput)
	{
		if (enableInput)
		{
			world.GetSingletonComponent<GameStateComponent>().DisableInput = 0;
		}
		else
		{
			world.GetSingletonComponent<GameStateComponent>().DisableInput = -1;
		}
		Log.Publish($"[Input][Kcc]:ChangeInputState set enable =  {enableInput}");
	}

	public static float GetPawnBodyScaleCoe(World world, uint entityID)
	{
		return 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entityID, EPropertyEnum.BodyScaleCoe);
	}

	public static bool IsRevengeTarget(World world, uint roleEntityId, out uint playerEntityId)
	{
		playerEntityId = 0u;
		Entity entity = world.GetEntity(roleEntityId);
		if (entity != null)
		{
			playerEntityId = entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
			Entity entity2 = world.GetEntity(playerEntityId);
			if (entity2 != null && entity2.HasTag(51))
			{
				return true;
			}
		}
		return false;
	}

	public static EConnectionState GetPlayerConnectionState(World world, Entity playerEntity)
	{
		PlayerIdComponent component = playerEntity.GetComponent<PlayerIdComponent, Game>();
		return world.GetMetaEntityByPlayerId(component.PlayerId)?.GetComponent<ReplicatedSessionComponent, Meta>().ConnectionState ?? EConnectionState.Disconnected;
	}

	public static int GetEntityCurCurrencyNum(World world, uint entityId)
	{
		if (world == null)
		{
			return 0;
		}
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		return BackPackUtils.GetItemNum(world, entityId, singletonComponent.CurrencyID);
	}

	public static int GetCurrencyID(World world)
	{
		if (world == null)
		{
			return 0;
		}
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		if (singletonComponent.CurrencyID > 0)
		{
			return singletonComponent.CurrencyID;
		}
		GameStateComponent singletonComponent2 = world.GetSingletonComponent<GameStateComponent>();
		GameStoreMode gameStoreMode = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStoreMode.Get((int)singletonComponent2.GameMode);
		if (gameStoreMode != null)
		{
			singletonComponent.CurrencyID = gameStoreMode.CurrencyId;
		}
		return singletonComponent.CurrencyID;
	}

	public static void ChangeModelState(World world, Entity entity, byte targetState = 0, float duration = -1f, float delayTime = 0f)
	{
		if (entity == null)
		{
			return;
		}
		RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component != null)
		{
			component.ModelState = targetState;
			if (component.ModelState == 1 && duration > 0f)
			{
				component.ResetModelStateTime = math.max(world.CommandFrameTime, component.ResetModelStateTime) + duration;
			}
			entity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
		}
	}

	public static void FreshKillStreakInfo(World world, Entity roleEntity, uint curKillStreak, uint frame = 0u)
	{
		if (roleEntity != null)
		{
			RoleAvatarInfoComponent component = roleEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				FreshKillStreakInfo(world, component.PlayerEntityId, curKillStreak, frame);
			}
		}
	}

	public static void FreshDeadStreakInfo(World world, uint playerEntityId, uint deadStreak)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
			if (component != null)
			{
				component.CurDeadStreakWithOutKill = deadStreak;
			}
		}
	}

	public static void FreshAliveKillInfo(World world, uint playerEntityId, uint aliveKill)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
			if (component != null)
			{
				component.AliveKill = aliveKill;
			}
		}
	}

	public static void FreshBountyKillNum(World world, uint playerEntityId, uint aliveKill)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
			if (component != null)
			{
				component.BountyKillNum = aliveKill;
			}
		}
	}

	public static uint GetCurBountyKillNumInfo(World world, uint playerEntityId)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
			if (component != null)
			{
				return component.BountyKillNum;
			}
		}
		return 0u;
	}

	public static void FreshKillStreakInfo(World world, uint playerEntityId, uint curKillStreak, uint frame = 0u)
	{
		if (frame == 0)
		{
			frame = world.CommandFrame;
		}
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			return;
		}
		PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
		if (component != null)
		{
			if (curKillStreak != 0)
			{
				component.CurKillStreak = curKillStreak;
				component.EndFrame = frame + GetContinuousKillDurationWindow(world, curKillStreak);
			}
			else
			{
				component.CurKillStreak = 0u;
				component.EndFrame = 0u;
			}
		}
	}

	public static uint GetContinuousKillDurationWindow(World world, uint curKillStreak)
	{
		float num = 5000f;
		world.GetService<IPbConfigService>(EServiceType.PbConfig);
		List<int> continuousKillDurationArray = GameConfigManager.GetGameModeConst(world).ContinuousKillDurationArray;
		if (continuousKillDurationArray == null || continuousKillDurationArray.Count < 1)
		{
			num = 5000f;
		}
		else if (continuousKillDurationArray.Count < curKillStreak)
		{
			num = continuousKillDurationArray[continuousKillDurationArray.Count - 1];
		}
		else
		{
			int index = math.max(0, (int)(curKillStreak - 1));
			num = continuousKillDurationArray[index];
		}
		return world.CalcFrameAfterSecs(num * 0.001f);
	}

	public static int GetKillRewardMoneyExtra(World world, uint playerEntityId)
	{
		world.GetService<IPbConfigService>(EServiceType.PbConfig);
		GameModeConst gameModeConst = GameConfigManager.GetGameModeConst(world);
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
			if (component == null)
			{
				return 0;
			}
			int num = 0;
			if (component.BountyKillNum != 0)
			{
				List<int> killRewardExtraAdd = gameModeConst.KillRewardExtraAdd;
				if (killRewardExtraAdd == null || killRewardExtraAdd.Count != 3)
				{
					return 0;
				}
				if (component.BountyKillNum >= killRewardExtraAdd[0])
				{
					long num2 = math.min(component.BountyKillNum, killRewardExtraAdd[0] + killRewardExtraAdd[2] - 1);
					for (int i = killRewardExtraAdd[0]; i <= num2; i++)
					{
						num += killRewardExtraAdd[1];
					}
				}
			}
			else if (component.CurDeadStreakWithOutKill != 0)
			{
				List<int> killRewardExtraCut = gameModeConst.KillRewardExtraCut;
				if (killRewardExtraCut == null || killRewardExtraCut.Count != 3)
				{
					return 0;
				}
				if (component.CurDeadStreakWithOutKill >= killRewardExtraCut[0])
				{
					long num3 = math.min(component.CurDeadStreakWithOutKill, killRewardExtraCut[0] + killRewardExtraCut[2] - 1);
					if (num3 < 0)
					{
						num3 = 0L;
					}
					for (int j = killRewardExtraCut[0]; j <= num3; j++)
					{
						num -= killRewardExtraCut[1];
					}
				}
			}
			return num;
		}
		return 0;
	}

	public static int GetCareerType(World world, Entity entity)
	{
		if (entity == null)
		{
			return 0;
		}
		if (!entity.HasTag(1001))
		{
			entity = GetCurrentRoleEntity(world, entity);
		}
		int playerRoleId = (int)entity.GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get(playerRoleId)?.CareerName ?? 0;
	}

	public static bool ShouldPlayEffect(World attachedWorld, Entity targetEntity)
	{
		if (attachedWorld.GetEntityActor<IEntityActor>(targetEntity) is IVisibleProxy visibleProxy && (visibleProxy.GetVisibleState() & (IVisibleProxy.VisibleState.OutsideFrustum | IVisibleProxy.VisibleState.OutOfRange | IVisibleProxy.VisibleState.Occluded)) != 0)
		{
			return false;
		}
		return true;
	}
}
