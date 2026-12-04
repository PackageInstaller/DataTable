#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CSnapCheat;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class GamePlayStaticUtils
{
	public static void ApplyDamageTo(World world, ApplyDamageInfo takeDamageInfo)
	{
		if (!LevelUtils.CheckInHurtPhase(world))
		{
			RecycleDamageInfo(ref takeDamageInfo);
			return;
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			ApplyDamageTo_Server(world, takeDamageInfo);
		}
		else if (world.IsRunningClient())
		{
			ApplyDamageTo_Client(world, takeDamageInfo);
		}
		RecycleDamageInfo(ref takeDamageInfo);
	}

	public static ApplyDamageInfo CreateDamageInfoByDamageReq(TakeDamageReq takeDamageReq)
	{
		if (takeDamageReq.TakeDamageReqStruct.DamageModeType == EDamageModeType.Point)
		{
			ApplyPointDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyPointDamageInfo>();
			oneObject.InitByDamageReq(ref takeDamageReq);
			return oneObject;
		}
		if (takeDamageReq.TakeDamageReqStruct.DamageModeType == EDamageModeType.Radial)
		{
			ApplyRadialDamageInfo oneObject2 = CommonObjectPool.Instance().GetOneObject<ApplyRadialDamageInfo>();
			oneObject2.InitByDamageReq(ref takeDamageReq);
			return oneObject2;
		}
		ApplyDamageInfo oneObject3 = CommonObjectPool.Instance().GetOneObject<ApplyDamageInfo>();
		oneObject3.InitByDamageReq(ref takeDamageReq);
		return oneObject3;
	}

	public static ApplyDamageInfo CreateDamageInfoByDamageNotify(ref TakeDamageNotify takeDamageNotify)
	{
		if (takeDamageNotify.takeDamageNotifyStruct.DamageModeType == EDamageModeType.Radial)
		{
			ApplyRadialDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyRadialDamageInfo>();
			oneObject.InitByTakeDamageNotify(ref takeDamageNotify);
			return oneObject;
		}
		if (takeDamageNotify.takeDamageNotifyStruct.DamageModeType == EDamageModeType.Point)
		{
			ApplyPointDamageInfo oneObject2 = CommonObjectPool.Instance().GetOneObject<ApplyPointDamageInfo>();
			oneObject2.InitByTakeDamageNotify(ref takeDamageNotify);
			return oneObject2;
		}
		ApplyDamageInfo oneObject3 = CommonObjectPool.Instance().GetOneObject<ApplyDamageInfo>();
		oneObject3.InitByTakeDamageNotify(ref takeDamageNotify);
		return oneObject3;
	}

	private static void ApplyDamageTo_Server(World world, ApplyDamageInfo takeDamageInfo)
	{
		if (takeDamageInfo == null || takeDamageInfo.TargetEntityID == 0)
		{
			return;
		}
		Entity entity = world.GetEntity(takeDamageInfo.CasterEntityID);
		Entity entity2 = world.GetEntity(takeDamageInfo.TargetEntityID);
		if (entity2 == null || entity == null || !ReplaceDamageCasterFromMinion(world, takeDamageInfo, entity, entity2) || !AntiCheatDamage_Server(world, takeDamageInfo, entity, entity2) || ConvertRayBulletDamageToElementDamage(world, takeDamageInfo))
		{
			return;
		}
		BaseCombatActorComponent component = entity2.GetComponent<BaseCombatActorComponent, Game>();
		if (component == null || component.BaseCombatActor == null)
		{
			return;
		}
		if (!CheckCanApplyDamage(world, takeDamageInfo.CasterEntityID, takeDamageInfo.TargetEntityID))
		{
			BattleLogHelper.PrintLog($"Damage refuse!Because current Mode Can't make TeamMateDamage,caster{takeDamageInfo.CasterEntityID},target{takeDamageInfo.TargetEntityID}", EBattleLogType.Damage);
			return;
		}
		DamageSettlementContext damageSettlementContext = new DamageSettlementContext
		{
			IsDebugLogOpen = false
		};
		DamageDebugSwitchSingletonComponent singletonComponent = world.GetSingletonComponent<DamageDebugSwitchSingletonComponent>();
		if (singletonComponent.IsDamageLogEnabled)
		{
			if (singletonComponent.IsOnlyRoleDamageLogEnabled)
			{
				damageSettlementContext.IsDebugLogOpen = PawnUtil.IsEntityRole(takeDamageInfo.CasterEntityID) || PawnUtil.IsEntityRole(takeDamageInfo.TargetEntityID);
			}
			else
			{
				damageSettlementContext.IsDebugLogOpen = true;
			}
		}
		damageSettlementContext.CasterEntityId = takeDamageInfo.CasterEntityID;
		damageSettlementContext.TargetEntityId = takeDamageInfo.TargetEntityID;
		damageSettlementContext.InitDamage = takeDamageInfo.DamageNum;
		damageSettlementContext.weaponDistanceAttenuationCoeff = takeDamageInfo.DistanceAttenuationCoeff;
		damageSettlementContext.multiWeaponCharge = takeDamageInfo.WeaponChargeMulti;
		damageSettlementContext.multiWeaponOverheat = takeDamageInfo.WeaponOverheatMulti;
		damageSettlementContext.multiWeaponEnergy = takeDamageInfo.WeaponEnergyMulti;
		damageSettlementContext.InitDamageWeapon = takeDamageInfo.WeaponInitDamage;
		damageSettlementContext.damageType = 0;
		if (takeDamageInfo is ApplyPointDamageInfo)
		{
			damageSettlementContext.damageType = 1;
		}
		else if (takeDamageInfo is ApplyRadialDamageInfo)
		{
			damageSettlementContext.damageType = 2;
		}
		CalMonsterSpecialAttrId(world, takeDamageInfo, ref damageSettlementContext);
		BroadCastEntityOnHit(world, takeDamageInfo, fromServer: true);
		CombatActor baseCombatActor = component.BaseCombatActor;
		if (!baseCombatActor.CanTakeDamageNow(world, entity2, ref damageSettlementContext))
		{
			return;
		}
		FixAttackerTurretTauntPriority(world, entity2, takeDamageInfo);
		if (takeDamageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			if (baseCombatActor.LastHitGroup == applyPointDamageInfo.HitGroup)
			{
				takeDamageInfo.isSameHitGroup = true;
			}
			else
			{
				takeDamageInfo.isSameHitGroup = false;
			}
			baseCombatActor.LastHitGroup = applyPointDamageInfo.HitGroup;
		}
		OnHitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<OnHitCommandArgs>();
		oneObject.CurApplyDamageInfo = takeDamageInfo;
		PassiveSkillUtils.DoCommand(world, takeDamageInfo.TargetEntityID, takeDamageInfo.CasterEntityID, CommandID.EOnHit, oneObject);
		OnGetHitCommandArgs oneObject2 = CommonObjectPool.Instance().GetOneObject<OnGetHitCommandArgs>();
		oneObject2.CurApplyDamageInfo = takeDamageInfo;
		PassiveSkillUtils.DoCommand(world, takeDamageInfo.CasterEntityID, takeDamageInfo.TargetEntityID, CommandID.EOnGetHit, oneObject2);
		bool flag = GetFinalPropertyValue(world, takeDamageInfo.TargetEntityID, EPropertyEnum.Armor) > 0.01f;
		baseCombatActor.CalcFinalDamage(world, takeDamageInfo, ref damageSettlementContext);
		if (takeDamageInfo.DamageNum > 0.001f)
		{
			OnCauseDamageCommandArgs oneObject3 = CommonObjectPool.Instance().GetOneObject<OnCauseDamageCommandArgs>();
			oneObject3.CurApplyDamageInfo = takeDamageInfo;
			PassiveSkillUtils.DoCommand(world, takeDamageInfo.TargetEntityID, takeDamageInfo.CasterEntityID, CommandID.ECauseDamage, oneObject3);
		}
		FixBodyPartDamage(world, entity2, takeDamageInfo);
		SetApplyDamageInfoCache(world, takeDamageInfo, bIsSet: true);
		takeDamageInfo.IsCanKillEntity = baseCombatActor.CanKillEntity(takeDamageInfo);
		takeDamageInfo.DidBreakArmor = flag && baseCombatActor.CanBreakArmor(takeDamageInfo);
		OnBeforeGetDamageCommandArgs oneObject4 = CommonObjectPool.Instance().GetOneObject<OnBeforeGetDamageCommandArgs>();
		oneObject4.CurApplyDamageInfo = takeDamageInfo;
		PassiveSkillUtils.DoCommand(world, takeDamageInfo.CasterEntityID, takeDamageInfo.TargetEntityID, CommandID.EOnBeforeGetDamage, oneObject4);
		baseCombatActor.ApplyFinalDamage(takeDamageInfo, ref damageSettlementContext);
		float3 logicPos = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		float3 logicPos2 = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		EDamageEntityType entityType = GetEntityType(entity);
		EDamageEntityType entityType2 = GetEntityType(entity2);
		uint entityRoleMonsterID = GetEntityRoleMonsterID(entity);
		uint entityRoleMonsterID2 = GetEntityRoleMonsterID(entity2);
		GameDamageEvent oneObject5 = CommonObjectPool.Instance().GetOneObject<GameDamageEvent>();
		oneObject5.AttackerEntityType = entityType;
		oneObject5.CasualtyEntityType = entityType2;
		oneObject5.AttackerMonsterRoleID = entityRoleMonsterID;
		oneObject5.CasualtyMonsterRoleID = entityRoleMonsterID2;
		oneObject5.AttackerEntityID = takeDamageInfo.CasterEntityID;
		oneObject5.CasualtyEntityID = takeDamageInfo.TargetEntityID;
		oneObject5.Distance = math.distance(logicPos, logicPos2);
		oneObject5.Damage = takeDamageInfo.DamageNum.TotalDamageNum;
		oneObject5.DamageHealth = damageSettlementContext.FinalDamageHealth;
		oneObject5.DamageArmor = damageSettlementContext.FinalDamageArmor;
		oneObject5.DamageWay = takeDamageInfo.DamageWay;
		oneObject5.DamageWayConfigId = takeDamageInfo.DamageWayConfigId;
		oneObject5.kill = takeDamageInfo.IsDamageKillEntity;
		oneObject5.FireTokenIndex = takeDamageInfo.FireTokenIndex;
		oneObject5.IsWeakDamage = takeDamageInfo.IsWeakDamage;
		oneObject5.BulletId = takeDamageInfo.BulletId;
		oneObject5.BDSource = takeDamageInfo.BDSource;
		oneObject5.BDRaiseValue = takeDamageInfo.BDRaiseValue;
		oneObject5.HatredEntityID = takeDamageInfo.HatredEntityID;
		takeDamageInfo.BDRaiseValue = null;
		OnHurtCommandArgs oneObject6 = CommonObjectPool.Instance().GetOneObject<OnHurtCommandArgs>();
		oneObject6.CurApplyDamageInfo = takeDamageInfo;
		PassiveSkillUtils.DoCommand(world, takeDamageInfo.CasterEntityID, takeDamageInfo.TargetEntityID, CommandID.EHurt, oneObject6);
		if (flag)
		{
			if (takeDamageInfo.WeaponArmorApplyCoe > GameConfigManager.DamageConfig.BreakArmorValue)
			{
				takeDamageInfo.HasArmorPiercing = true;
			}
		}
		else if (takeDamageInfo.IsWeakDamage)
		{
			takeDamageInfo.IsCritical = true;
		}
		if (takeDamageInfo.IsDamageKillEntity)
		{
			baseCombatActor.KilledByDamage(takeDamageInfo);
			damageSettlementContext.isKill = 1;
		}
		SendDamageInfoToClient(world, takeDamageInfo, entity2);
		if (takeDamageInfo.DamageWay == EDamageWay.RayBullet && PawnUtil.IsRole(entity))
		{
			(entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole).UpdateDamageTarget(world, takeDamageInfo.TargetEntityID);
		}
		SetApplyDamageInfoCache(world, takeDamageInfo, bIsSet: false);
		GameStatisEventUtil.AddEvent(world, oneObject5);
	}

	private static bool AntiCheatDamage_Server(World world, ApplyDamageInfo takeDamageInfo, Entity casterEntity, Entity targetEntity)
	{
		if (!world.GetSingletonComponent<AntiCheatSwitchSingletonComponent>().ENABLE_ANTICHEAT_CHECK_WEAPON)
		{
			return true;
		}
		if (AntiCheatServerUtil.AntiCheat_IsFireHit(world, casterEntity, takeDamageInfo))
		{
			takeDamageInfo.DamageNum = 0;
			takeDamageInfo.IsAntiCheat = true;
			SendDamageInfoToClient(world, takeDamageInfo, targetEntity);
			return false;
		}
		return true;
	}

	private static bool ReplaceDamageCasterFromMinion(World world, ApplyDamageInfo takeDamageInfo, Entity casterEntity, Entity targetEntity)
	{
		takeDamageInfo.HatredEntityID = takeDamageInfo.CasterEntityID;
		if (PawnUtil.IsMinion(casterEntity))
		{
			MinionContextComponent component = casterEntity.GetComponent<MinionContextComponent>();
			takeDamageInfo.CasterEntityID = component.MasterId;
			takeDamageInfo.DamageWay = EDamageWay.Minion;
			if (component.BDSource.BDSourceId != 0)
			{
				takeDamageInfo.BDSource = component.BDSource;
			}
			if (world.GetEntity(component.MasterId) == null)
			{
				return false;
			}
		}
		return true;
	}

	private static bool ConvertRayBulletDamageToElementDamage(World world, ApplyDamageInfo takeDamageInfo)
	{
		if (takeDamageInfo.DamageWay != EDamageWay.RayBullet || takeDamageInfo.IsConvertedElementDamage)
		{
			return false;
		}
		if (takeDamageInfo.DamageTags != null && takeDamageInfo.DamageTags.Count != 0 && (Enumerable.Count(takeDamageInfo.DamageTags) != 1 || takeDamageInfo.DamageTags[0] != 100))
		{
			return false;
		}
		takeDamageInfo.IsConvertedElementDamage = true;
		float num = 1f;
		if ((double)num > 0.001)
		{
			ConvertRayBulletDamageToOneElement(world, takeDamageInfo, num, EPropertyEnum.RayBulletDamageConvertToFire, 101, out var proportion);
			num -= proportion;
		}
		if ((double)num > 0.001)
		{
			ConvertRayBulletDamageToOneElement(world, takeDamageInfo, num, EPropertyEnum.RayBulletDamageConvertToAcid, 102, out var proportion2);
			num -= proportion2;
		}
		if ((double)num > 0.001)
		{
			ConvertRayBulletDamageToOneElement(world, takeDamageInfo, num, EPropertyEnum.RayBulletDamageConvertToIce, 103, out var proportion3);
			num -= proportion3;
		}
		if ((double)num > 0.001)
		{
			ConvertRayBulletDamageToOneElement(world, takeDamageInfo, num, EPropertyEnum.RayBulletDamageConvertToElectric, 104, out var proportion4);
			num -= proportion4;
		}
		if ((double)num > 0.001)
		{
			takeDamageInfo.DamageNum *= num;
			return false;
		}
		return true;
	}

	private static void ConvertRayBulletDamageToOneElement(World world, ApplyDamageInfo takeDamageInfo, float remain, EPropertyEnum propertyEnum, int tag, out float proportion)
	{
		proportion = 0f;
		if (!((double)remain <= 0.001))
		{
			float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(world, takeDamageInfo.CasterEntityID, propertyEnum);
			proportion = math.min(remain, finalPropertyValue);
			if ((double)proportion <= 0.001)
			{
				proportion = 0f;
				return;
			}
			ApplyDamageInfo applyDamageInfo = takeDamageInfo.CopyOne();
			applyDamageInfo.DamageNum = takeDamageInfo.DamageNum * proportion;
			applyDamageInfo.IsConvertedElementDamage = true;
			applyDamageInfo.AddTag(tag);
			ApplyDamageTo(world, applyDamageInfo);
		}
	}

	public static EDamageEntityType GetEntityType(Entity entity)
	{
		if (entity == null)
		{
			return EDamageEntityType.None;
		}
		if (entity.HasTag(1001))
		{
			return EDamageEntityType.Role;
		}
		if (entity.HasTag(1018))
		{
			return EDamageEntityType.Turret;
		}
		if (entity.HasTag(1021))
		{
			return EDamageEntityType.Soldier;
		}
		if (entity.HasTag(1026))
		{
			return EDamageEntityType.Dragon;
		}
		if (entity.HasTag(1027))
		{
			return EDamageEntityType.SmallDragon;
		}
		if (entity.HasTag(1028))
		{
			return EDamageEntityType.Zako;
		}
		if (entity.HasTag(1015))
		{
			return EDamageEntityType.Normal;
		}
		if (entity.HasTag(1016))
		{
			return EDamageEntityType.Elite;
		}
		if (entity.HasTag(1017))
		{
			return EDamageEntityType.Boss;
		}
		if (entity.HasTag(1023))
		{
			return EDamageEntityType.ObstacleItem;
		}
		if (entity.HasTag(47))
		{
			return EDamageEntityType.Wild;
		}
		return EDamageEntityType.None;
	}

	public static uint GetEntityRoleMonsterID(Entity entity)
	{
		if (entity == null)
		{
			return 0u;
		}
		if (entity.HasTag(1001))
		{
			return entity.GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		}
		if (entity.HasTag(1003))
		{
			return (uint)entity.GetComponent<MonsterInfoComponent>().InstanceInfo.Id;
		}
		return 0u;
	}

	private static void ApplyDamageTo_Client(World world, ApplyDamageInfo takeDamageInfo)
	{
		TakeDamageReq item = new TakeDamageReq();
		if (takeDamageInfo is ApplyPointDamageInfo pointDamageInfo)
		{
			item = TakeDamageReq.CreatePointReq(pointDamageInfo);
		}
		else if (takeDamageInfo is ApplyRadialDamageInfo radialDamageInfo)
		{
			item = TakeDamageReq.CreateRadialReq(radialDamageInfo);
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendDamageInfoReliable>.Index) is SendDamageInfoReliable sendDamageInfoReliable)
		{
			sendDamageInfoReliable.DamageReqs.Add(item);
			ReliableEventUtil.ClientSendReliableEvent(world, sendDamageInfoReliable);
			BroadCastEntityOnHit(world, takeDamageInfo, fromServer: false);
		}
	}

	private static void CalMonsterSpecialAttrId(World world, ApplyDamageInfo applyDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		if (GameModeUtils.IsPVEMode(world) && world.GetEntity(applyDamageInfo.CasterEntityID) != null && world.GetEntity(applyDamageInfo.CasterEntityID).HasTag(1003))
		{
			int specialAttrId = world.GetEntity(applyDamageInfo.CasterEntityID).GetComponent<MonsterInfoComponent, Game>().SpecialAttrId;
			MonsterAttribute monsterAttribute = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterAttribute.Get(specialAttrId);
			if (monsterAttribute != null)
			{
				ref ObscuredFloat initTotalDamageNum = ref applyDamageInfo.DamageNum.InitTotalDamageNum;
				initTotalDamageNum = (float)initTotalDamageNum * monsterAttribute.AttackRate;
				ref ObscuredFloat totalDamageNum = ref applyDamageInfo.DamageNum.TotalDamageNum;
				totalDamageNum = (float)totalDamageNum * monsterAttribute.AttackRate;
				damageSettlementContext.monsterAttributeAttackRate = monsterAttribute.AttackRate;
			}
		}
	}

	private static bool CheckCanApplyDamage(World world, uint casterEntityID, uint targetEntityID)
	{
		if (!TeamUtils.IsHostile(world, casterEntityID, targetEntityID) && !GameConfigManager.GetCurModeConfigData(world).CheckFriendDamage)
		{
			return false;
		}
		return true;
	}

	private static void SetApplyDamageInfoCache(World world, ApplyDamageInfo applyDamageInfo, bool bIsSet)
	{
		Entity entity = world.GetEntity(applyDamageInfo.TargetEntityID);
		Entity entity2 = world.GetEntity(applyDamageInfo.CasterEntityID);
		BaseCombatActorComponent baseCombatActorComponent = entity?.GetComponent<BaseCombatActorComponent, Game>();
		BaseCombatActorComponent baseCombatActorComponent2 = entity2?.GetComponent<BaseCombatActorComponent, Game>();
		if (baseCombatActorComponent != null && baseCombatActorComponent.BaseCombatActor != null && baseCombatActorComponent.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
		{
			if (bIsSet)
			{
				combatBasePawnActor.CacheApplyDamageInfo(applyDamageInfo);
			}
			else
			{
				combatBasePawnActor.ResetCacheApplyDamageInfo();
			}
		}
		if (baseCombatActorComponent2 != null && baseCombatActorComponent2.BaseCombatActor != null && baseCombatActorComponent2.BaseCombatActor is CombatBasePawnActor combatBasePawnActor2)
		{
			if (bIsSet)
			{
				combatBasePawnActor2.CacheApplyDamageInfo(applyDamageInfo);
			}
			else
			{
				combatBasePawnActor2.ResetCacheApplyDamageInfo();
			}
		}
	}

	private static void RecycleDamageInfo(ref ApplyDamageInfo applyDamageInfo)
	{
		CommonObjectPool.Instance().RecycleToPool(ref applyDamageInfo);
	}

	private static void SendDamageInfoToClient(World world, ApplyDamageInfo takeDamageInfo, Entity targetEntity)
	{
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable = ReliableMsgManager.Alloc(ReliableEventIndex<SendDamageInfoNotifyReliable>.Index) as SendDamageInfoNotifyReliable;
		TakeDamageNotify takeDamageNotify = TakeDamageNotify.Create(takeDamageInfo);
		sendDamageInfoNotifyReliable.TakeDamageNotify = takeDamageNotify;
		sendDamageInfoNotifyReliable.RequestFrame = 0u;
		ReliableEventUtil.ServerSendReliableEvent(world, sendDamageInfoNotifyReliable);
	}

	public static void ApplyHealEffectTo(World world, ApplyHealInfo applyHealInfo)
	{
		if (!LevelUtils.CheckInHurtPhase(world))
		{
			CommonObjectPool.Instance().RecycleToPool(ref applyHealInfo);
			return;
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			ApplyHealEffectTo_Server(world, applyHealInfo);
		}
		else if (world.IsRunningClient())
		{
			ApplyHealEffectTo_Client(world, applyHealInfo);
		}
		CommonObjectPool.Instance().RecycleToPool(ref applyHealInfo);
	}

	public static void ClientReceiveHealEffectNotify(World world, BattleHealNotifyKeyMsg keyMsg)
	{
	}

	private static void ApplyHealEffectTo_Client(World world, ApplyHealInfo applyHealInfo)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendHealInfoReliable>.Index) is SendHealInfoReliable sendHealInfoReliable)
		{
			sendHealInfoReliable.TargetEntityId = applyHealInfo.TargetEntityId;
			sendHealInfoReliable.CasterEntityId = applyHealInfo.CasterEntityId;
			sendHealInfoReliable.HealWay = applyHealInfo.HealWay;
			sendHealInfoReliable.HealNum = applyHealInfo.HealNum;
			sendHealInfoReliable.OriginalSenderId = applyHealInfo.OriginalSenderId;
			sendHealInfoReliable.IsOverHealToArmor = applyHealInfo.IsOverHealToArmor;
			sendHealInfoReliable.BDSource = applyHealInfo.BDSource;
			applyHealInfo.SetGamePlayTagContainer(world, sendHealInfoReliable.TagId);
			ReliableEventUtil.ClientSendReliableEvent(world, sendHealInfoReliable);
			CommonObjectPool.Instance().RecycleToPool(ref applyHealInfo);
		}
	}

	private static void ApplyHealEffectTo_Server(World world, ApplyHealInfo applyHealInfo)
	{
		Entity entity = world.GetEntity(applyHealInfo.TargetEntityId);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			return;
		}
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
		if (component == null || component.BaseCombatActor == null)
		{
			return;
		}
		CalculateHealEffect(world, applyHealInfo);
		CombatActor baseCombatActor = component.BaseCombatActor;
		if (!baseCombatActor.CanTakeHealNow())
		{
			return;
		}
		baseCombatActor.ApplyFinalHeal(applyHealInfo);
		if (!BDUtils.ApproximatelyGreater(applyHealInfo.RealHealNum.HealthNum, 0f) && !BDUtils.ApproximatelyGreater(applyHealInfo.RealHealNum.ArmorNum, 0f))
		{
			return;
		}
		if (BDUtils.ApproximatelyGreater(applyHealInfo.RealHealNum.HealthNum, 0f))
		{
			Entity entity2 = world.GetEntity(applyHealInfo.CasterEntityId);
			if (entity2 != null && PawnUtil.IsRole(entity2))
			{
				ApplyHealCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealCommandArgs>();
				oneObject.Init(applyHealInfo);
				PassiveSkillUtils.DoCommand(world, applyHealInfo.TargetEntityId, applyHealInfo.CasterEntityId, CommandID.EApplyHeal, oneObject);
			}
			if (PawnUtil.IsRole(entity))
			{
				OnGetHealCommandArgs oneObject2 = CommonObjectPool.Instance().GetOneObject<OnGetHealCommandArgs>();
				oneObject2.Init(applyHealInfo);
				PassiveSkillUtils.DoCommand(world, applyHealInfo.CasterEntityId, applyHealInfo.TargetEntityId, CommandID.EOnGetHeal, oneObject2);
			}
		}
		if (PawnUtil.IsRole(entity))
		{
			AddHealedRoleToList(world, entity.ID);
		}
		uint originalSenderId = ((applyHealInfo.OriginalSenderId != 0) ? applyHealInfo.OriginalSenderId : applyHealInfo.CasterEntityId);
		if (applyHealInfo.HealWay != EHealWay.Auto)
		{
			HealGameEvent oneObject3 = CommonObjectPool.Instance().GetOneObject<HealGameEvent>();
			oneObject3.CasterEntityId = applyHealInfo.CasterEntityId;
			oneObject3.TargetEntityId = applyHealInfo.TargetEntityId;
			oneObject3.OriginalSenderId = originalSenderId;
			oneObject3.HealArmorNum = applyHealInfo.HealNum.ArmorNum;
			oneObject3.HealHealthNum = applyHealInfo.HealNum.HealthNum;
			oneObject3.RealHealArmorNum = applyHealInfo.RealHealNum.ArmorNum;
			oneObject3.RealHealHpNum = applyHealInfo.RealHealNum.HealthNum;
			oneObject3.BDSource = applyHealInfo.BDSource;
			GameStatisEventUtil.AddEvent(world, oneObject3);
		}
	}

	private static void CalculateHealEffect(World world, ApplyHealInfo applyHealInfo)
	{
		ref ObscuredFloat healthNum = ref applyHealInfo.HealNum.HealthNum;
		healthNum = (float)healthNum * (1f + GetFinalPropertyValue(world, applyHealInfo.TargetEntityId, EPropertyEnum.GetTreatmentRate, applyHealInfo.GetGamePlayTagContainer()));
		ref ObscuredFloat armorNum = ref applyHealInfo.HealNum.ArmorNum;
		armorNum = (float)armorNum * (1f + GetFinalPropertyValue(world, applyHealInfo.TargetEntityId, EPropertyEnum.GetTreatmentRate, applyHealInfo.GetGamePlayTagContainer()));
		ref ObscuredFloat healthNum2 = ref applyHealInfo.HealNum.HealthNum;
		healthNum2 = (float)healthNum2 * (1f + GetFinalPropertyValue(world, applyHealInfo.CasterEntityId, EPropertyEnum.ApplyTreatmentRate, applyHealInfo.GetGamePlayTagContainer()));
		ref ObscuredFloat armorNum2 = ref applyHealInfo.HealNum.ArmorNum;
		armorNum2 = (float)armorNum2 * (1f + GetFinalPropertyValue(world, applyHealInfo.CasterEntityId, EPropertyEnum.ApplyTreatmentRate, applyHealInfo.GetGamePlayTagContainer()));
	}

	private static void SendHealNotifyToClient(World world, ApplyHealInfo applyHealInfo)
	{
	}

	private static void AddHealedRoleToList(World world, uint targetEntityId)
	{
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent != null && !singletonComponent.HealedRoleEntityIdList.Contains(targetEntityId))
		{
			singletonComponent.HealedRoleEntityIdList.Add(targetEntityId);
		}
	}

	[Obsolete]
	private static Entity? GetLocalPlayerEntity(World world)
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

	public static bool CheckIsLocalRole(World _world, uint _roleId)
	{
		Entity playerEntityByRoleId = GetPlayerEntityByRoleId(_world, _roleId);
		if (playerEntityByRoleId == null)
		{
			return false;
		}
		Entity localPlayerEntity = GetLocalPlayerEntity(_world);
		if (localPlayerEntity == null)
		{
			return false;
		}
		return localPlayerEntity.ID == playerEntityByRoleId.ID;
	}

	public static void GetKillDissolveConfig(World _world, out float delay, out float duration)
	{
		delay = -1f;
		duration = -1f;
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(_world);
		if (curModeConfigData != null)
		{
			delay = curModeConfigData.KillDissolveDelay;
			duration = curModeConfigData.KillDissolveDuration;
		}
	}

	public static void ServerGetAllPlayerEntity(World world, ref List<Entity> allPlayerEntity)
	{
		world.IsRunningClient();
		allPlayerEntity.Clear();
		AllConnectedPlayerIdComponent singletonComponent = world.GetSingletonComponent<AllConnectedPlayerIdComponent>();
		if (singletonComponent == null || singletonComponent.AllConnectedPlayerId == null)
		{
			return;
		}
		foreach (uint item in singletonComponent.AllConnectedPlayerId)
		{
			Entity pawnEntityByPlayerId = ContextEntityIndicesExtensions.GetPawnEntityByPlayerId(world, item);
			if (pawnEntityByPlayerId != null)
			{
				allPlayerEntity.Add(pawnEntityByPlayerId);
			}
		}
	}

	public static void GetAllEnemy(World world, ref List<Entity> allMonsterList)
	{
		HashSet<uint> monsterSet = world.GetSingletonComponent<MonsterInstanceComponent>().MonsterSet;
		allMonsterList.Clear();
		foreach (uint item in monsterSet)
		{
			allMonsterList.Add(world.GetEntity(item));
		}
	}

	public static Entity? GetPlayerControlRole(World world, uint playerEntityID)
	{
		Entity entity = world.GetEntity(playerEntityID);
		return GetPlayerControlRole(world, entity);
	}

	public static Entity? GetPlayerControlRole(World _world, Entity _playerEntity)
	{
		if (_playerEntity == null)
		{
			return null;
		}
		PlayerCurrentRoleComponent component = _playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return _world.GetEntity(component.CurrentRoleEntityId);
	}

	public static Entity? GetPlayerControlRoleByRole(World _world, uint roleEntityID)
	{
		if (_world == null)
		{
			return null;
		}
		return GetPlayerControlRoleByRole(_world, _world.GetEntity(roleEntityID));
	}

	public static Entity? GetPlayerControlRoleByRole(World _world, Entity _roleEntity)
	{
		Entity playerEntityByRole = GetPlayerEntityByRole(_world, _roleEntity);
		if (playerEntityByRole == null)
		{
			return null;
		}
		return GetPlayerControlRole(_world, playerEntityByRole);
	}

	public static void GetPlayerControlRoleList(World world, uint playerEntityID, List<uint> resultList)
	{
		Entity entity = world.GetEntity(playerEntityID);
		if (entity == null)
		{
			return;
		}
		PlayerRoleComponent component = entity.GetComponent<PlayerRoleComponent, Game>();
		if (component != null)
		{
			resultList.Clear();
			for (int i = 0; i < component.RoleEntityIds.Count; i++)
			{
				resultList.Add(component.RoleEntityIds.get_Item(i));
			}
		}
	}

	public static Entity? GetPlayerEntityByRole(World _world, Entity _roleEntity)
	{
		if (_world == null)
		{
			return null;
		}
		if (_roleEntity == null)
		{
			return null;
		}
		RoleAvatarInfoComponent component = _roleEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return _world.GetEntity(component.PlayerEntityId);
	}

	public static Entity GetPlayerEntityByRoleId(World _world, uint _roleEntityId)
	{
		return GetPlayerEntityByRole(_world, _world.GetEntity(_roleEntityId));
	}

	public static uint GetPlayerEntityIdByRoleId(World _world, uint _roleEntityId)
	{
		return GetPlayerEntityIdByRole(_world, _world.GetEntity(_roleEntityId));
	}

	public static uint GetPlayerEntityIdByRole(World _world, Entity _roleEntity)
	{
		if (_world == null)
		{
			return 0u;
		}
		if (_roleEntity == null)
		{
			return 0u;
		}
		return _roleEntity.GetComponent<RoleAvatarInfoComponent, Game>()?.PlayerEntityId ?? 0;
	}

	public static bool CheckIsVisualPlayerRole(World _world, uint _entityId)
	{
		if (_world == null)
		{
			return false;
		}
		Entity entity = _world.GetEntity(_entityId);
		return CheckIsVisualPlayerRole(_world, entity);
	}

	public static bool CheckIsVisualPlayerRole(World _world, Entity _roleEntity)
	{
		if (_world == null)
		{
			return false;
		}
		if (_roleEntity == null)
		{
			return false;
		}
		if (!PawnUtil.CheckEntityType(_roleEntity, GameTagEnumExtend.RolePawnTag))
		{
			return false;
		}
		RoleAvatarStateComponent component = _roleEntity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return 1 == component.visualState;
	}

	public static float GetOriginPropertyValue(World world, uint entityId, EPropertyEnum propertyEnum)
	{
		return PropertyUtils.GetOriginPropertyValue(world, entityId, propertyEnum);
	}

	public static float GetValueByValueGetter(World world, uint userId, int valueGetterConfigId)
	{
		return PropertyUtils.GetValueByValueGetter(world, userId, valueGetterConfigId);
	}

	public static float GetFinalPropertyValue(World world, uint entityId, EPropertyEnum propertyEnum, GamePlayTagContainerCfg matchTag = null, List<BDRaisePropertyValue> CollectBDRaising = null, float BDRaisingScale = 1f)
	{
		return PropertyUtils.GetFinalPropertyValue(world, entityId, propertyEnum, matchTag, CollectBDRaising, BDRaisingScale);
	}

	public static void ChangeProperty(World world, uint entityId, EPropertyEnum propertyEnum, float changeValue)
	{
		PropertyUtils.ChangeProperty(world, entityId, propertyEnum, changeValue);
	}

	public static void OverridePropertyNoCommand(World world, uint entityId, EPropertyEnum propertyEnum, float overrideNum)
	{
		PropertyUtils.OverridePropertyNoCommand(world, entityId, propertyEnum, overrideNum);
	}

	public static void OverrideProperty(World world, uint entityId, EPropertyEnum propertyEnum, float overrideNum)
	{
		PropertyUtils.OverrideProperty(world, entityId, propertyEnum, overrideNum);
	}

	public static float ApplyPropertyModifier(World world, EPropertyEnum propertyEnum, float originValue, uint ownerEntityId, GamePlayTagContainerCfg matchTag = null)
	{
		return PropertyUtils.ApplyPropertyModifier(world, propertyEnum, originValue, ownerEntityId, matchTag);
	}

	public static void RefreshNetOwnerId(World world)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			NetOwnerIDComponent singletonComponent = world.GetSingletonComponent<NetOwnerIDComponent>();
			AllConnectedPlayerIdComponent singletonComponent2 = world.GetSingletonComponent<AllConnectedPlayerIdComponent>();
			if (singletonComponent != null && singletonComponent2 != null && singletonComponent2.AllConnectedPlayerId.Count > 0)
			{
				uint netOwnerId = singletonComponent2.AllConnectedPlayerId.First();
				singletonComponent.NetOwnerId = netOwnerId;
				world.GetSingletonEntity().ModifyComponent<NetOwnerIDComponent>(1);
			}
		}
	}

	private static void BroadCastEntityOnHit(World world, ApplyDamageInfo applyDamageInfo, bool fromServer)
	{
		if (!world.IsStandalone || fromServer)
		{
			FBattleOnHitMD args = new FBattleOnHitMD
			{
				TargetID = applyDamageInfo.TargetEntityID,
				SelfID = applyDamageInfo.CasterEntityID,
				DamageWay = applyDamageInfo.DamageWay,
				HitTypeMask = applyDamageInfo.HitTypeMask
			};
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(9000u, applyDamageInfo.CasterEntityID, args);
		}
	}

	public static void CalFinalDamageByTypeAndAttribute(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		damageInfo.ArmorApplyCoe = 1f;
		damageInfo.WeaponArmorApplyCoe = 1f;
		if (damageInfo.DamageAttributeMark == EDamageAttributeMarkers.Normal)
		{
			CalFinalDamage_Normal(world, damageInfo, ref damageSettlementContext);
		}
		else if (damageInfo.DamageAttributeMark == EDamageAttributeMarkers.RealDamage)
		{
			CalFinalDamage_Real(world, damageInfo, ref damageSettlementContext);
		}
	}

	public static float GetModifyDamageNumByTag(World world, uint entityId, GamePlayTagContainerCfg damageTag, float damageNum, int damageType = 0)
	{
		float num = damageNum;
		Entity entity = world.GetEntity(entityId);
		if (entity == null || damageTag == null)
		{
			return num;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return num;
		}
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			if (component.AppendBuffData.buffInstanceList[i] is DamageChangeBuff damageChangeBuff)
			{
				num = damageChangeBuff.ApplyModifier(world, damageTag, num, damageType);
			}
		}
		return num;
	}

	public static float GetModifyPropertyBuffNumByTag(World world, uint entityId, GamePlayTagContainerCfg buffTag, float propertyNum)
	{
		float num = propertyNum;
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return num;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return num;
		}
		Dictionary<int, BuffBase> buffInstanceDict = component.AppendBuffData.buffInstanceDict;
		for (int i = 0; i < component.AppendBuffData.ExtraPropertyChangeList.Count; i++)
		{
			if (buffInstanceDict.TryGetValue(component.AppendBuffData.ExtraPropertyChangeList[i], out var value) && value is ExtraPropertyChangeBuff extraPropertyChangeBuff)
			{
				num = extraPropertyChangeBuff.ApplyModifier(world, buffTag, num);
			}
		}
		return num;
	}

	public static float GetAoePropertyModifyByTag(World world, uint aoeOwnerEntityId, List<int> aoeTag, float baseValue, EPropertyEnum propertyEnum)
	{
		float num = baseValue;
		Entity entity = world.GetEntity(aoeOwnerEntityId);
		if (entity == null || aoeTag == null)
		{
			return num;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return num;
		}
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			if (component.AppendBuffData.buffInstanceList[i] is AoePropertyChangeBuff aoePropertyChangeBuff)
			{
				num = aoePropertyChangeBuff.ApplyModifier(aoeTag, num, propertyEnum);
			}
		}
		return num;
	}

	public static float GetBulletPropertyModifyByTag(World world, uint bulletOwnerEntityId, List<int> bulletTag, float baseValue, EPropertyEnum propertyEnum)
	{
		float num = baseValue;
		Entity entity = world.GetEntity(bulletOwnerEntityId);
		if (entity == null || bulletTag == null)
		{
			return num;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return num;
		}
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			if (component.AppendBuffData.buffInstanceList[i] is BulletPropertyChangeBuff bulletPropertyChangeBuff)
			{
				num = bulletPropertyChangeBuff.ApplyModifier(bulletTag, num, propertyEnum);
			}
		}
		return num;
	}

	private static FDamageNum CalFinalDamage_Normal(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		float num = damageInfo.DamageNum.NormalDamageNum;
		GamePlayTagContainerCfg gamePlayTagContainerCfg = null;
		gamePlayTagContainerCfg = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		gamePlayTagContainerCfg.AddTagListToContainer(world, damageInfo.DamageTags);
		float num2 = 1f;
		float num3 = 1f;
		float num4 = 1f;
		float num5 = 1f;
		float num6 = 1f;
		float num7 = 1f;
		List<BDRaisePropertyValue> list = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list2 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list3 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list4 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list5 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list6 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list7 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list8 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list9 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list10 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		float toMonsterDamageRate = GetToMonsterDamageRate(world, damageInfo, list5);
		num2 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, HitTypeMask.GetFireColliderHurtRateEnumByHitTypeMask(world, damageInfo.HitTypeMask, damageInfo.HitBodyPartID), gamePlayTagContainerCfg, list);
		if (num2 != 1f)
		{
			num2 *= 1f + GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.ColliderDestroyRate, gamePlayTagContainerCfg, list, num2);
		}
		bool flag = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.Armor) > 0f;
		if (flag)
		{
			damageInfo.HitTypeMask |= 2048;
			damageInfo.ArmorApplyCoe = 1f + GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.ArmorDamageRate, gamePlayTagContainerCfg);
		}
		else
		{
			damageInfo.ArmorApplyCoe = 1f;
		}
		float num8 = 1f;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			Entity entity = world.GetEntity(applyPointDamageInfo.WeaponEntityId);
			if (entity == null || !WeaponUtil.IsWeaponEntity(world, entity))
			{
				num8 = 1f;
			}
			else if (!flag)
			{
				if (HitTypeMask.HitMaskHasEnum(damageInfo.HitTypeMask, EFireColliderHardness.Weak) || (GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.BulletWeaknessHitTimes) > 0f && damageInfo is ApplyPointDamageInfo))
				{
					num8 = WeaponUtil.GetDamageWeaknessScale(world, entity, damageInfo.CasterEntityID, list6, gamePlayTagContainerCfg);
					num3 *= 1f + GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.WeaknessDamageRate, gamePlayTagContainerCfg, list2);
					if (GetOriginPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.BulletWeaknessHitTimes) > 0f)
					{
						ChangeProperty(world, damageInfo.CasterEntityID, EPropertyEnum.BulletWeaknessHitTimes, -1f);
					}
					damageInfo.IsWeakDamage = true;
				}
				else
				{
					num8 = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.WeaponBaseDamageRate, null, list6);
				}
			}
		}
		float finalPropertyValue = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.CauseDamageRate, gamePlayTagContainerCfg, list8);
		float finalPropertyValue2 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.BeHurtDamageRate, gamePlayTagContainerCfg, list7);
		if ((EEntityArchetype)((EntityIdentity)damageInfo.CasterEntityID).ArchetypeId == World.EntityTypeNameToArchetype("Role") && world.GetEntity(damageInfo.TargetEntityID).HasTag(1003) && GameModeUtils.IsPVEMode(world))
		{
			num5 = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.DealMonsterDamageRate, gamePlayTagContainerCfg, list4);
		}
		if (world.GetEntity(damageInfo.TargetEntityID).HasTag(1001))
		{
			num4 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.RoleBeHurtRateCoe, gamePlayTagContainerCfg, list3);
		}
		num6 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.DefenseRate, gamePlayTagContainerCfg, list9);
		num7 = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.MultiplyCauseDamageRate, gamePlayTagContainerCfg, list10);
		CalculateBDRaise(num, list8, damageInfo);
		num *= 1f + finalPropertyValue;
		damageSettlementContext.casterDamageRate = 1f + finalPropertyValue;
		CalculateBDRaise(num, list7, damageInfo);
		num *= 1f + finalPropertyValue2;
		damageSettlementContext.hurtDamageRate = 1f + finalPropertyValue2;
		CalculateBDRaise(num, list, damageInfo);
		num *= num2;
		damageSettlementContext.fireColliderHurtRate = num2;
		CalculateBDRaise(num, list6, damageInfo);
		num *= num8;
		damageSettlementContext.weaponDamageRate = num8;
		CalculateBDRaise(num, list2, damageInfo);
		num *= num3;
		damageSettlementContext.weaknessDamageRate = num3;
		damageSettlementContext.shouldApplySettlementRates = true;
		CalculateBDRaise(num, list5, damageInfo);
		num *= toMonsterDamageRate;
		damageSettlementContext.toMonsterDamageRate = toMonsterDamageRate;
		CalculateBDRaise(num, list4, damageInfo);
		num *= num5;
		damageSettlementContext.dealMonsterDamageRate = num5;
		CalculateBDRaise(num, list3, damageInfo);
		num *= num4;
		damageSettlementContext.roleHurtDamageRate = num4;
		float num9 = num;
		num *= 1f / (1f + num6);
		CalculateBDRaise_Apportion(num - num9, list9, num6, damageInfo);
		damageSettlementContext.denfenseRate = 1f / (1f + num6);
		CalculateBDRaise(num, list10, damageInfo);
		num *= num7;
		damageSettlementContext.multiplyCauseDamageRate = num7;
		float num10 = damageInfo.DamageNum.PenetrateArmorDamageNum;
		CalculateBDRaise(num10, list8, damageInfo);
		num10 *= 1f + finalPropertyValue;
		CalculateBDRaise(num10, list7, damageInfo);
		num10 *= 1f + finalPropertyValue2;
		CalculateBDRaise(num10, list, damageInfo);
		num10 *= num2;
		CalculateBDRaise(num10, list6, damageInfo);
		num10 *= num8;
		CalculateBDRaise(num10, list2, damageInfo);
		num10 *= num3;
		CalculateBDRaise(num10, list5, damageInfo);
		num10 *= toMonsterDamageRate;
		float num11 = num10;
		num10 *= 1f / (1f + num6);
		CalculateBDRaise_Apportion(num10 - num11, list9, num6, damageInfo);
		CalculateBDRaise(num10, list10, damageInfo);
		num10 *= num7;
		damageInfo.DamageNum.WeaponDamageRate = num8;
		damageInfo.DamageNum.DamageCorrectCoe = (1f + finalPropertyValue) * (1f + finalPropertyValue2) * (1f / (1f + num6)) * num4 * num5;
		damageInfo.DamageNum.NormalDamageNum = num;
		damageInfo.DamageNum.PenetrateArmorDamageNum = num10;
		CommonObjectPool.Instance().RecycleToPool(ref gamePlayTagContainerCfg);
		ReleaseBDRaisePropertyValue(list);
		ReleaseBDRaisePropertyValue(list2);
		ReleaseBDRaisePropertyValue(list3);
		ReleaseBDRaisePropertyValue(list4);
		ReleaseBDRaisePropertyValue(list5);
		ReleaseBDRaisePropertyValue(list6);
		ReleaseBDRaisePropertyValue(list7);
		ReleaseBDRaisePropertyValue(list8);
		ReleaseBDRaisePropertyValue(list9);
		ReleaseBDRaisePropertyValue(list10);
		return damageInfo.DamageNum;
	}

	public static void CalculateBDRaise(float baseValue, List<BDRaisePropertyValue> BDlist, ApplyDamageInfo damageInfo)
	{
		if (BDlist == null)
		{
			return;
		}
		foreach (BDRaisePropertyValue item in BDlist)
		{
			float value = baseValue * item.Value;
			damageInfo.RegisterBDDamageValue(item.BDSource, value);
		}
	}

	public static void CalculateBDRaise_Apportion(float baseValue, List<BDRaisePropertyValue> BDlist, float totalCoef, ApplyDamageInfo damageInfo)
	{
		if ((double)math.abs(totalCoef) < 0.0001)
		{
			foreach (BDRaisePropertyValue item in BDlist)
			{
				damageInfo.RegisterBDDamageValue(item.BDSource, 0f);
			}
			return;
		}
		if (BDlist == null)
		{
			return;
		}
		foreach (BDRaisePropertyValue item2 in BDlist)
		{
			float value = baseValue * item2.Value / totalCoef;
			damageInfo.RegisterBDDamageValue(item2.BDSource, value);
		}
	}

	public static void ReleaseBDRaisePropertyValue(List<BDRaisePropertyValue> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				BDRaisePropertyValue obj = list[i];
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Release(list);
		}
	}

	private static FDamageNum CalFinalDamage_Real(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		float num = damageInfo.DamageNum.NormalDamageNum;
		float num2 = 1f;
		num2 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, HitTypeMask.GetFireColliderHurtRateEnumByHitTypeMask(world, damageInfo.HitTypeMask, damageInfo.HitBodyPartID));
		if (num2 != 1f)
		{
			num2 *= 1f + GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.ColliderDestroyRate);
		}
		bool flag = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.Armor) > 0f;
		if (flag)
		{
			damageInfo.HitTypeMask |= 2048;
		}
		float num3 = 1f;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			Entity entity = world.GetEntity(applyPointDamageInfo.WeaponEntityId);
			if (entity == null || !WeaponUtil.IsWeaponEntity(world, entity))
			{
				num3 = 1f;
			}
			else if (!flag)
			{
				num3 = ((!HitTypeMask.HitMaskHasEnum(damageInfo.HitTypeMask, EFireColliderHardness.Weak)) ? GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.WeaponBaseDamageRate) : WeaponUtil.GetDamageWeaknessScale(world, entity, damageInfo.CasterEntityID));
			}
		}
		float finalPropertyValue = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.CauseDamageRate);
		float finalPropertyValue2 = GetFinalPropertyValue(world, damageInfo.TargetEntityID, EPropertyEnum.BeHurtDamageRate);
		float finalPropertyValue3 = GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.MultiplyCauseDamageRate);
		if (num2 <= 1f)
		{
			num2 = 1f;
		}
		if (finalPropertyValue2 <= 1f)
		{
			num2 = 1f;
		}
		damageSettlementContext.isRealDamage = 1;
		damageSettlementContext.shouldApplySettlementRates = false;
		damageSettlementContext.casterDamageRate = 1f + finalPropertyValue;
		damageSettlementContext.hurtDamageRate = 1f + finalPropertyValue2;
		damageSettlementContext.fireColliderHurtRate = num2;
		damageSettlementContext.weaponDamageRate = num3;
		damageSettlementContext.multiplyCauseDamageRate = finalPropertyValue3;
		damageSettlementContext.armorDamageRate = 1f;
		damageSettlementContext.healthDamageRate = 1f;
		damageSettlementContext.weaknessDamageRate = 1f;
		num = num * (1f + finalPropertyValue) * (1f + finalPropertyValue2) * num2 * num3 * finalPropertyValue3;
		float num4 = (float)damageInfo.DamageNum.PenetrateArmorDamageNum * (1f + finalPropertyValue) * (1f + finalPropertyValue2) * num2 * num3;
		damageInfo.DamageNum.WeaponDamageRate = num3;
		damageInfo.DamageNum.DamageCorrectCoe = (1f + finalPropertyValue) * (1f + finalPropertyValue2) * num2;
		damageInfo.DamageNum.NormalDamageNum = num;
		damageInfo.DamageNum.PenetrateArmorDamageNum = num4;
		return damageInfo.DamageNum;
	}

	private static float GetToMonsterDamageRate(World world, ApplyDamageInfo applyDamageInfo, List<BDRaisePropertyValue> CollectBDRaising = null)
	{
		float num = 1f;
		int archetypeId = ((EntityIdentity)applyDamageInfo.CasterEntityID).ArchetypeId;
		Entity entity = world.GetEntity(applyDamageInfo.TargetEntityID);
		if (entity == null)
		{
			return num;
		}
		if (archetypeId != (int)World.EntityTypeNameToArchetype("Role"))
		{
			return num;
		}
		if (entity.HasTag(1028))
		{
			return num + GetFinalPropertyValue(world, applyDamageInfo.CasterEntityID, EPropertyEnum.NormalMonsterDamageRate, null, CollectBDRaising);
		}
		if (entity.HasTag(1015))
		{
			return num + GetFinalPropertyValue(world, applyDamageInfo.CasterEntityID, EPropertyEnum.NormalMonsterDamageRate, null, CollectBDRaising);
		}
		if (entity.HasTag(1016))
		{
			return num + GetFinalPropertyValue(world, applyDamageInfo.CasterEntityID, EPropertyEnum.EliteMonsterDamageRate, null, CollectBDRaising);
		}
		if (entity.HasTag(1017))
		{
			return num + GetFinalPropertyValue(world, applyDamageInfo.CasterEntityID, EPropertyEnum.BossMonsterDamageRate, null, CollectBDRaising);
		}
		return num;
	}

	private static void FixBodyPartDamage(World world, Entity targetEntity, ApplyDamageInfo takeDamageInfo)
	{
		EFireColliderHardness eFireColliderHardness = HitTypeMask.HasAnyBodyPart(takeDamageInfo.HitTypeMask);
		if (eFireColliderHardness == EFireColliderHardness.None)
		{
			return;
		}
		EPropertyEnum ePropertyEnum = EPropertyEnum.None;
		BodyPartStruct bodyPartStruct;
		if (takeDamageInfo.HitBodyPartID > 0 && eFireColliderHardness == EFireColliderHardness.NormalPart)
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(world).GetBodyPartConfig(takeDamageInfo.HitBodyPartID);
			if (bodyPartConfig != null)
			{
				ePropertyEnum = (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum);
			}
		}
		else if (HitTypeMask.TryGetBodyPartStruct(eFireColliderHardness, out bodyPartStruct))
		{
			ePropertyEnum = bodyPartStruct.HealthProperty;
		}
		if (ePropertyEnum == EPropertyEnum.None || targetEntity == null)
		{
			return;
		}
		PropertyComponent component = targetEntity.GetComponent<PropertyComponent>();
		if (component == null || !component.PropertyDictionary.ContainsKey(ePropertyEnum))
		{
			return;
		}
		float finalPropertyValue = GetFinalPropertyValue(world, targetEntity.ID, ePropertyEnum);
		if (finalPropertyValue <= 1E-05f)
		{
			Log.Publish($"[FixBodyPartDamage]  health zero. healthProperty:{ePropertyEnum}  id:{targetEntity.ID}");
			return;
		}
		float originValue = takeDamageInfo.DamageNum.NormalDamageNum;
		originValue = ApplyPropertyModifier(world, EPropertyEnum.BodyPartDamageCoe, originValue, takeDamageInfo.CasterEntityID);
		if (originValue - finalPropertyValue > 0f)
		{
			takeDamageInfo.DamageNum.NormalDamageNum = finalPropertyValue;
			takeDamageInfo.DamageNum.TotalDamageNum = finalPropertyValue + (float)takeDamageInfo.DamageNum.PenetrateArmorDamageNum;
		}
	}

	private static void FixAttackerTurretTauntPriority(World world, Entity targetEntity, ApplyDamageInfo takeDamageInfo)
	{
		if (takeDamageInfo == null || takeDamageInfo.CasterEntityID == 0)
		{
			return;
		}
		Entity entity = world.GetEntity(takeDamageInfo.CasterEntityID);
		if (entity != null && entity.HasTag(45) && targetEntity.HasTag(1001))
		{
			uint num = 60000u;
			if (GameModeUtils.IsARAMorARAMRankMode(world))
			{
				num += world.GetSingletonComponent<ARAMGameModeComponent>().GetNextAvailableID();
			}
			OverridePropertyNoCommand(world, entity.ID, EPropertyEnum.TurretTaunt, num);
		}
	}

	public static bool IsInStatusEffect(World world, uint targetEntityID, EStatusEffectType type)
	{
		Entity entity = world.GetEntity(targetEntityID);
		if (entity == null)
		{
			return false;
		}
		return StatusEffectHandler.IsInStatusState(world, entity.ID, type);
	}

	public static GamePlayTag AllocGamePlayTag(World world, int tagID)
	{
		if (!world.GetSingletonComponent<ProcessedConfigSingletonComponent>().GamePlayTagDic.TryGetValue(tagID, out GamePlayTag value))
		{
			return null;
		}
		return value;
	}

	public static void AddGamePlayTag(World world, uint targetEntityId, int tagID)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AddGamePlayTag_Server(world, targetEntityId, tagID);
		}
		else
		{
			AddGamePlayTag_Client(world, targetEntityId, tagID);
		}
	}

	public static void RemoveGamePlayTag(World world, uint targetEntityId, int tagID)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			RemoveGamePlayTag_Server(world, targetEntityId, tagID);
		}
		else
		{
			RemoveGamePlayTag_Client(world, targetEntityId, tagID);
		}
	}

	public static bool HasTag(World world, uint targetEntityId, int tagID)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return false;
		}
		return entity.GetComponent<GamePlayTagComponent, Game>()?.m_GamePlayTagContainer.HasTag(world, tagID) ?? false;
	}

	public static bool HasTagByMatchType(World world, uint targetEntityId, GamePlayTagContainerCfg matchContainer, EGamePlayTagMatchType matchType)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return false;
		}
		return entity.GetComponent<GamePlayTagComponent, Game>()?.m_GamePlayTagContainer.HasTagByMatchType(world, matchContainer, matchType) ?? false;
	}

	private static void AddGamePlayTag_Client(World world, uint targetEntityId, int tagID)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendChangeGamePlayTagInfoReliable>.Index) is SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable)
		{
			sendChangeGamePlayTagInfoReliable.targetEntityId = targetEntityId;
			sendChangeGamePlayTagInfoReliable.tagID = tagID;
			sendChangeGamePlayTagInfoReliable.controlType = 0;
			ReliableEventUtil.ClientSendReliableEvent(world, sendChangeGamePlayTagInfoReliable);
		}
	}

	private static void AddGamePlayTag_Server(World world, uint targetEntityId, int tagID)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null)
		{
			GamePlayTagComponent component = entity.GetComponent<GamePlayTagComponent, Game>();
			if (component != null)
			{
				component.m_GamePlayTagContainer.AddTag(world, tagID);
				FGamePlayTagNotifyInfo gamePlayTagNotifyInfo = new FGamePlayTagNotifyInfo
				{
					TagID = tagID,
					TargetEntityId = targetEntityId,
					ControlType = 0
				};
				BattleGamePlayTagNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleGamePlayTagNotifyKeyMsg>();
				oneObject.GamePlayTagNotifyInfo = gamePlayTagNotifyInfo;
				BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
			}
		}
	}

	private static void RemoveGamePlayTag_Client(World world, uint targetEntityId, int tagID)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendChangeGamePlayTagInfoReliable>.Index) is SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable)
		{
			sendChangeGamePlayTagInfoReliable.targetEntityId = targetEntityId;
			sendChangeGamePlayTagInfoReliable.tagID = tagID;
			sendChangeGamePlayTagInfoReliable.controlType = 1;
			ReliableEventUtil.ClientSendReliableEvent(world, sendChangeGamePlayTagInfoReliable);
		}
	}

	private static void RemoveGamePlayTag_Server(World world, uint targetEntityId, int tagID)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null)
		{
			GamePlayTagComponent component = entity.GetComponent<GamePlayTagComponent, Game>();
			if (component != null)
			{
				component.m_GamePlayTagContainer.RemoveTag(world, tagID);
				FGamePlayTagNotifyInfo gamePlayTagNotifyInfo = new FGamePlayTagNotifyInfo
				{
					TagID = tagID,
					TargetEntityId = targetEntityId,
					ControlType = 1
				};
				BattleGamePlayTagNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleGamePlayTagNotifyKeyMsg>();
				oneObject.GamePlayTagNotifyInfo = gamePlayTagNotifyInfo;
				BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
			}
		}
	}

	public static string GetSocketNameByIndex(World world, int socketIndex)
	{
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbIntToSocketNameConfig.DataMap.TryGetValue(socketIndex, out var value))
		{
			return value.SocketName;
		}
		return "";
	}

	[Conditional("LOG_ADDITIONAL")]
	public static void PrintDamageLog(uint entityId, string msg)
	{
		_ = ((EntityIdentity)entityId).EntityType;
		_ = 12;
	}

	[Conditional("DEBUG")]
	private static void OutputDamageDebugInfoLog(ref DamageSettlementContext damageSettlementContext, Dictionary<uint, float> BDRaiseValue, List<int>? damageTags)
	{
	}

	private static void SendDamageDetailDebugLogToClient(World world, ref DamageSettlementContext damageSettlementContext, Dictionary<uint, float> BDRaiseValue, List<int>? damageTags)
	{
	}
}
