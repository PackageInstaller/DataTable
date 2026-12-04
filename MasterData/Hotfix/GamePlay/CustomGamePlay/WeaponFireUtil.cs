using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class WeaponFireUtil
{
	public static List<uint> CacheIgnoreEntityIds = new List<uint>(10);

	private const int _maxIterNum = 10;

	public static bool IsDecayRecoilDuringFireState(World world, Entity wpEntity, BaseFireLogicComponent fireLogic)
	{
		if (fireLogic == null)
		{
			return false;
		}
		_ = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		return WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode)?.DecayRecoilDuringFireState ?? false;
	}

	public static bool IsWeaponInState(Entity wpEntity, EWeaponMainStateType mainStateType)
	{
		if (wpEntity == null)
		{
			return false;
		}
		return WeaponStateUtil.GetWeaponBaseState(wpEntity) == mainStateType;
	}

	public static void SetWeaponCurMainStateType(World world, Entity weaponEntity, EWeaponMainStateType newWeaponMainStateType)
	{
		if (weaponEntity != null)
		{
			weaponEntity.GetComponent<WeaponFSMComponent, Game>().RequestStateChange(world, EWeaponLayer.BaseLayer, (byte)newWeaponMainStateType, weaponEntity.ID);
			weaponEntity.ModifyComponent<WeaponFSMComponent, Game>(1);
			CombatActor combatActor = weaponEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
			if (combatActor != null && combatActor is CombatActorWeapon combatActorWeapon)
			{
				combatActorWeapon.WeaponActor?.OnEnterMainState(newWeaponMainStateType);
			}
		}
	}

	public static void SetWeaponCurAdditiveStateType(World world, Entity weaponEntity, EWeaponUpperAdditiveStateType newStateType)
	{
		if (weaponEntity == null)
		{
			return;
		}
		WeaponFSMComponent component = weaponEntity.GetComponent<WeaponFSMComponent, Game>();
		EWeaponUpperAdditiveStateType currentUpperAdditiveState = (EWeaponUpperAdditiveStateType)component.CurrentUpperAdditiveState;
		component.RequestStateChange(world, EWeaponLayer.UpperAdditiveLayer, (byte)newStateType, weaponEntity.ID);
		weaponEntity.ModifyComponent<WeaponFSMComponent, Game>(1);
		if (weaponEntity.IsAutonomousEntity(world) && world.IsRunningClient())
		{
			int index = ReliableEventIndex<WeaponStateNotifyReliableMsg>.Index;
			Entity ownerEntity = GetOwnerEntity(world, weaponEntity);
			if (ReliableMsgManager.Alloc(index) is WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg)
			{
				weaponStateNotifyReliableMsg.RequestFrame = 0u;
				weaponStateNotifyReliableMsg.State = (byte)newStateType;
				weaponStateNotifyReliableMsg.WeaponLayer = EWeaponLayer.UpperAdditiveLayer;
				weaponStateNotifyReliableMsg.WeaponEntityId = weaponEntity.ID;
				weaponStateNotifyReliableMsg.OwnerRoleEntityId = ownerEntity?.ID ?? 0;
				ReliableEventUtil.ClientSendReliableEvent(world, weaponStateNotifyReliableMsg);
			}
		}
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(4010u, currentUpperAdditiveState, newStateType);
	}

	public static void RefreshFireContinueTime(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, fireLogic.m_FireMode);
		fireLogic.m_FireContinueTime = world.CommandFrameTime + weaponFireLogicValue.FireContinueInternel;
		if ((int)fireLogic.m_ShotFired < weaponFireLogicValue.FireContinueMax)
		{
			AddShotFireCount(fireLogic, 1);
		}
	}

	public static void AddShotFireCount(BaseFireLogicComponent baseFireCom, int count)
	{
		baseFireCom.m_ShotFired += count;
	}

	public static Entity GetOwnerEntity(World world, Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return null;
		}
		WeaponCurrentStateComponent component = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return world.GetEntity(component.OwnerEntityID);
	}

	public static uint GetOwnerEntityRoleId(World world, Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return 0u;
		}
		WeaponCurrentStateComponent component = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return 0u;
		}
		return world.GetEntity(component.OwnerEntityID)?.GetComponent<RoleAvatarInfoComponent, Game>().m_PlayerRoleId ?? 0;
	}

	public static BaseFireLogicComponent GetWeaponCurrentFireLogic(Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return null;
		}
		WeaponFireStateComponent component = wpEntity.GetComponent<WeaponFireStateComponent, Game>();
		if (component == null)
		{
			return null;
		}
		int currentFireMode = (int)component.m_CurrentFireMode;
		return GetWeaponFireLogicByMode(wpEntity, currentFireMode);
	}

	public static float CalculateWeaponColdTime(Entity wpEntity, World world)
	{
		WeaponFireStateLocalComponent component = wpEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
		BaseFireLogicComponent weaponCurrentFireLogic = GetWeaponCurrentFireLogic(wpEntity);
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		float fireInterval = WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, weaponCurrentFireLogic.m_FireMode).FireLogicData.FireInterval;
		WeaponParamLocalComponent component2 = wpEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component2 != null)
		{
			fireInterval = WeaponStateUtil.GetWeaponActiveBaseState(wpEntity).GetFireInterval(world);
			component2.mCurFireInterval = fireInterval;
		}
		float num = (float)(world.CommandFrame - component.m_BeginFireFrame) * world.ConstantCommandFrameInterval;
		if (num - fireInterval >= 0f)
		{
			return 0f;
		}
		return fireInterval - num;
	}

	private static BaseFireLogicComponent GetWeaponFireLogicByMode(Entity wpEntity, int firemode)
	{
		WeaponParamLocalComponent component = wpEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component?.AllFireLogics != null)
		{
			if (component.AllFireLogics.Count > firemode)
			{
				return component.AllFireLogics[firemode];
			}
			if (component.AllFireLogics[0] != null)
			{
				return component.AllFireLogics[0];
			}
		}
		return null;
	}

	public static bool AmmoCanFire(Entity ownerEntity, Entity wpEntity, BaseFireLogicComponent fireLogic, World world)
	{
		if (!PawnUtil.IsAlive(ownerEntity))
		{
			return false;
		}
		if (ownerEntity == null || wpEntity == null || fireLogic == null)
		{
			return false;
		}
		ushort shootBulletNum = WeaponUtil.GetShootBulletNum(world, wpEntity, ownerEntity, fireLogic.m_FireMode);
		ClipDataComponent weaponClipComponent = GetWeaponClipComponent(world, wpEntity);
		FireMode fireMode = fireLogic.m_FireMode;
		if (weaponClipComponent.GetAmmoCount(fireMode) >= shootBulletNum)
		{
			return true;
		}
		return false;
	}

	public static ClipDataComponent GetWeaponClipComponent(World world, Entity wpEntity)
	{
		return wpEntity?.GetComponent<ClipDataComponent, Game>();
	}

	public static void ResetWeaponClipDataComponent(World world, Entity wpEntity)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		uint ownerEntityID = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID;
		Entity entity = world.GetEntity(ownerEntityID);
		if (entity != null)
		{
			ResetWeaponClipDataComponent(world, wpEntity, entity, weaponId);
		}
	}

	public static void ResetWeaponClipDataComponent(World world, Entity wpEntity, Entity ownerEntity, uint weaponId)
	{
		ClipDataComponent weaponClipComponent = GetWeaponClipComponent(world, wpEntity);
		WeaponParamLocalComponent component = wpEntity.GetComponent<WeaponParamLocalComponent>();
		weaponClipComponent.OnReset();
		for (int i = 0; i < component.AllFireLogics.Count; i++)
		{
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, (FireMode)i);
			if (weaponFireLogicValue != null)
			{
				ushort finalInitCarriedAmmo = WeaponUtil.GetFinalInitCarriedAmmo(world, wpEntity, ownerEntity, weaponId, weaponFireLogicValue.CarriedAmmoCount);
				ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, ownerEntity, weaponFireLogicValue.ClipAmmoCount);
				weaponClipComponent.SetAmmoCount((FireMode)i, finalMaxClipAmmo);
				weaponClipComponent.SetCurrentCarriedAmmoCount((FireMode)i, finalInitCarriedAmmo);
				wpEntity.ModifyComponent<ClipDataComponent, Game>(1);
			}
		}
	}

	private static void ConsumeAmmo(World world, Entity ownerEntity, Entity wpEntity, BaseFireLogicComponent fireLogic)
	{
		ushort shootBulletNum = WeaponUtil.GetShootBulletNum(world, wpEntity, ownerEntity, fireLogic.m_FireMode);
		wpEntity.GetComponent<ClipDataComponent, Game>().FireIndex_V2++;
		AddAmmo(world, wpEntity, fireLogic, -shootBulletNum);
	}

	public static void AddAmmo(World world, Entity wpEntity, BaseFireLogicComponent fireLogicComp, int addAmmoCount)
	{
		Entity ownerEntity = GetOwnerEntity(world, wpEntity);
		if (ownerEntity != null)
		{
			ClipDataComponent weaponClipComponent = GetWeaponClipComponent(world, wpEntity);
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, wpEntity, fireLogicComp.m_FireMode);
			FireMode fireMode = fireLogicComp.m_FireMode;
			ushort x = weaponClipComponent.TryAddAmmoCount(fireMode, (short)addAmmoCount);
			ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, ownerEntity, weaponFireLogicValue.ClipAmmoCount);
			ushort num = MathExtendUtils.Clamp(x, 0, finalMaxClipAmmo);
			weaponClipComponent.SetAmmoCount(fireMode, num);
			SameFireLogicAmmoData(world, wpEntity, fireLogicComp);
			wpEntity.ModifyComponent<ClipDataComponent, Game>(1);
		}
	}

	public static void SameFireLogicAmmoData(World world, Entity wpEntity, BaseFireLogicComponent fireLogic)
	{
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, wpEntity);
		ClipDataComponent weaponClipComponent = GetWeaponClipComponent(world, wpEntity);
		FireMode fireMode = fireLogic.m_FireMode;
		if (weaponPersistenceConfigData.UseCommonAmmos)
		{
			FireMode fireMode2 = ((fireLogic.m_FireMode == FireMode.First) ? FireMode.Second : FireMode.First);
			BaseFireLogicComponent weaponSpecifiedFireLogic = GetWeaponSpecifiedFireLogic(wpEntity, fireMode2);
			if (weaponSpecifiedFireLogic != null)
			{
				weaponClipComponent.SetAmmoCount(weaponSpecifiedFireLogic.m_FireMode, weaponClipComponent.GetAmmoCount(fireMode));
				weaponClipComponent.SetCurrentCarriedAmmoCount(weaponSpecifiedFireLogic.m_FireMode, weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode));
				wpEntity.ModifyComponent<ClipDataComponent, Game>(1);
			}
		}
	}

	public static BaseFireLogicComponent GetWeaponSpecifiedFireLogic(Entity wpEntity, FireMode fireMode)
	{
		WeaponParamLocalComponent component = wpEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component != null && component.AllFireLogics.Count > (int)fireMode)
		{
			return component.AllFireLogics[(int)fireMode];
		}
		return null;
	}

	public static void ResetShotFireCount_Autonomous(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogicInstant)
	{
		fireLogicInstant.m_currRealShotFireAmount = 0;
		SetFireCountValue(wpEntity, 0);
	}

	public static float GetSpreadMultiCoeff(World world, Entity wpEntity, Entity ownerEntity, BaseFireLogicComponent fireLogic)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
		float result = 1f;
		if (weaponFireLogicValue != null)
		{
			result = weaponFireLogicValue.SpreadMultiple;
			result = WeaponUtil.GetSpread(world, ownerEntity, result);
		}
		return result;
	}

	public static bool StartCalcWeaponFire_LineTrace(World world, Entity wpEntity, Entity ownerEntity, float3 startPos, float3 dir, ref List<ImpactInfo> impactList, bool withDetailPenetration, bool withDamage, List<uint> ignoreEntityIds = null)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, ownerEntity);
		return StartCalcWeaponFire_LineTrace(world, ownerEntity.ID, weaponId, ownerEntity.ID, teamGroupId, startPos, dir, 0, ref impactList, withDetailPenetration, withDamage, ignoreEntityIds);
	}

	public static bool StartCalcWeaponFire_LineTrace(World world, uint wpEntityID, uint weaponID, uint ownerEntityID, ETeam ownerGroupId, float3 startPos, float3 dir, int PenetratedTimes, ref List<ImpactInfo> impactList, bool withDetailPenetration, bool withDamage, List<uint> ignoreEntityIds = null)
	{
		HitTempData instance = HitTempData.Instance;
		instance.Reset();
		instance.forPos = startPos;
		instance.lastPenePos = startPos;
		instance.weaponEntityId = wpEntityID;
		instance.weaponId = weaponID;
		instance.dir = math.normalizesafe(dir);
		instance.forDistance = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponID)?.WeaponRange ?? 200f;
		instance.IgnoreEntityIds = ignoreEntityIds;
		if (withDamage)
		{
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponID, FireMode.First);
			instance.nDamage = weaponFireLogicValue.Damage;
		}
		instance.traceFlag = PhysicsLayerDefine.GetAttackCheckFlag(ownerGroupId);
		instance.ownerEntityID = ownerEntityID;
		WeaponFireLogicInstantConfigData weaponFireLogicValue2 = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, instance.weaponId, FireMode.First);
		Entity entity = world.GetEntity(instance.ownerEntityID);
		if (entity == null || entity.IsAutonomousEntity(world))
		{
			DoCalcTpsWeaponFire_LineTrace(world, instance, weaponFireLogicValue2, ref impactList, withDetailPenetration, withDamage, PenetratedTimes);
		}
		else
		{
			SimulationWeaponFire_LineTrace(world, instance, ref impactList);
		}
		instance.IgnoreEntityIds = null;
		return impactList.Count > 0;
	}

	private static void DoCalcTpsWeaponFire_LineTrace(World world, HitTempData hitTempData, WeaponFireLogicInstantConfigData fireLogicInstant, ref List<ImpactInfo> impactList, bool withDetailPenetration, bool withDamage, int penetrateCount = 0)
	{
		bool flag = world.IsRunningDedicatedServer();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		float beenCausedDamage = 0f;
		int num = penetrateCount;
		int num2 = 0;
		float3 float5 = math.normalizesafe(hitTempData.dir) * 0.01f;
		bool flag2 = false;
		bool flag3 = false;
		ImpactInfo pForHit = new ImpactInfo();
		while (pForHit.Reset() && num2 < 10 && num >= 0 && hitTempData.forDistance > 0f && service.SingleLineCheckWithIgnore(world, hitTempData.forPos, hitTempData.dir, hitTempData.forDistance, hitTempData.traceFlag, ref pForHit, hitTempData.IgnoreEntityIds))
		{
			flag2 = false;
			flag3 = false;
			hitTempData.pForHit = pForHit;
			if (!hitTempData.JudgeInstanceId())
			{
				break;
			}
			uint hitPawnEntityId = pForHit.HitPawnEntityId;
			Entity entity = world.GetEntity(pForHit.HitPawnEntityId);
			bool flag4 = entity?.HasTag(1018) ?? false;
			bool flag5 = entity?.HasTag(1025) ?? false;
			if (hitPawnEntityId != 0 && !TeamUtils.IsHostile(world, hitTempData.ownerEntityID, hitPawnEntityId) && !flag4 && !flag5)
			{
				hitTempData.Step();
				hitTempData.forPos = pForHit.HitLocation + float5;
				continue;
			}
			if ((uint)pForHit.HitEntityId != 0)
			{
				if (pForHit.ObstacleOcclusionType == EObstacleItemOcclusionType.BulletTransparent)
				{
					hitTempData.Step();
					hitTempData.forPos = pForHit.HitLocation + float5;
					continue;
				}
				Entity entity2 = world.GetEntity(pForHit.HitEntityId);
				if (entity2 != null)
				{
					IEntityActor entityActor = world.GetEntityActor<IEntityActor>(entity2);
					if (entityActor != null && entityActor is IBeHitTriggerAble beHitTriggerAble)
					{
						beHitTriggerAble.OnHit(world, pForHit);
					}
					else if (withDamage)
					{
						beenCausedDamage += (float)hitTempData.nDamage;
					}
				}
				else if (withDamage)
				{
					beenCausedDamage += (float)hitTempData.nDamage;
				}
				Entity targetEntity;
				if (flag)
				{
					ImpactInfo target = new ImpactInfo();
					ImpactInfo.Copy(pForHit, ref target);
					impactList.Add(target);
				}
				else if (CheckIsHitRoleWithNoPhysic(world, hitTempData, pForHit.HitEntityId, impactList, out targetEntity))
				{
					if (withDamage && hitTempData.nDamage <= 0)
					{
						break;
					}
					hitTempData.Step();
					flag2 = HitRoleWithNoPhysic_NoDetailPenetration(world, ref hitTempData, hitTempData.pForHit, hitTempData.traceFlag, service, targetEntity, hitTempData.lastPenePos, hitTempData.dir, hitTempData.forDistance, ref impactList);
					flag3 = true;
				}
				else if (!HitSceneArticle(world, service, ref pForHit, ref hitTempData, fireLogicInstant, ref impactList, ref beenCausedDamage, withDamage))
				{
					break;
				}
			}
			else if (!HitSceneArticle(world, service, ref pForHit, ref hitTempData, fireLogicInstant, ref impactList, ref beenCausedDamage, withDamage))
			{
				break;
			}
			hitTempData.forPos = pForHit.HitLocation + float5;
			if (!flag3 || flag2)
			{
				num--;
			}
			num2++;
		}
		_ = 10;
	}

	private static void SimulationWeaponFire_LineTrace(World world, HitTempData hitTempData, ref List<ImpactInfo> impactList)
	{
		float3 float5 = math.normalizesafe(hitTempData.dir) * 0.01f;
		int num = 0;
		ImpactInfo impactInfo = new ImpactInfo();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		while (num < 2 && hitTempData.forDistance > 0f && impactInfo.Reset() && service.SingleLineCheckWithIgnore(world, hitTempData.forPos, hitTempData.dir, hitTempData.forDistance, hitTempData.traceFlag, ref impactInfo, hitTempData.IgnoreEntityIds))
		{
			hitTempData.pForHit = impactInfo;
			if (!hitTempData.JudgeInstanceId())
			{
				break;
			}
			if ((uint)impactInfo.HitEntityId != 0 && impactInfo.ObstacleOcclusionType == EObstacleItemOcclusionType.BulletTransparent)
			{
				hitTempData.Step();
				hitTempData.forPos = impactInfo.HitLocation + float5;
				continue;
			}
			num++;
			hitTempData.Step();
			hitTempData.forPos = impactInfo.HitLocation + float5;
			uint hitPawnEntityId = impactInfo.HitPawnEntityId;
			bool flag = world.GetEntity(impactInfo.HitPawnEntityId)?.HasTag(1018) ?? false;
			if (hitPawnEntityId == 0 || TeamUtils.IsHostile(world, hitTempData.ownerEntityID, hitPawnEntityId) || flag)
			{
				impactList.Add(impactInfo);
			}
		}
	}

	public static bool StartCalcWeaponFire_LineTrace_V2(World world, Entity wpEntity, Entity ownerEntity, float3 startPos, float3 dir, ref List<ImpactInfo> impactList, CombatActorWeapon_Instant combatActor, int instantBulletId)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, ownerEntity);
		return StartCalcWeaponFire_LineTrace_V2(world, weaponId, wpEntity.ID, ownerEntity.ID, teamGroupId, startPos, dir, ref impactList, combatActor.InstantFireSystem, instantBulletId);
	}

	public static bool StartCalcWeaponFire_LineTrace_V2(World world, uint weaponId, uint wpEntityId, uint ownerEntityId, ETeam teamGroupId, float3 startPos, float3 dir, ref List<ImpactInfo> impactList, InstantFireBulletSystem instantFireSystem, int instantBulletId)
	{
		InstantFireBulletSpawnParameter spawnParameter = new InstantFireBulletSpawnParameter
		{
			SpawnPosition = startPos,
			SpawnDirection = math.normalizesafe(dir),
			CasterEntityId = wpEntityId,
			OwnerEntityId = ownerEntityId,
			BulletId = instantBulletId,
			WeaponId = weaponId,
			TeamGroupID = teamGroupId
		};
		InstantFireBullet item = InstantFireBulletFactory.InitBullet(world, ref spawnParameter);
		instantFireSystem.InstantBullets.Clear();
		instantFireSystem.InstantBullets.Add(item);
		if (instantFireSystem.Execute(ref impactList))
		{
			return true;
		}
		return false;
	}

	private static bool HitRoleWithNoPhysic_NoDetailPenetration(World world, ref HitTempData hitTempData, ImpactInfo estimateHit, int traceFlag, IPhysicsService physic, Entity targetEntity, float3 startPosition, float3 dir, float limitDistance, ref List<ImpactInfo> impactList)
	{
		bool flag = HitTempData.IsNeedCheckDetailCollider(targetEntity);
		bool flag2 = false;
		ImpactInfo impactInfo = new ImpactInfo();
		if (flag)
		{
			flag2 = physic.SingleLineCheckNoPhysics(world, targetEntity.ID, startPosition, dir, limitDistance, traceFlag, ref impactInfo);
			if (!flag2)
			{
				return flag2;
			}
		}
		else
		{
			impactInfo = estimateHit;
		}
		AddDetailHitToImpactListAndUpdate(impactInfo, ref hitTempData, ref impactList);
		return flag2;
	}

	private static void AddDetailHitToImpactListAndUpdate(ImpactInfo detailHit, ref HitTempData hitTempData, ref List<ImpactInfo> impactList)
	{
		if (detailHit.Distance > 0f)
		{
			detailHit.ThroughWallCount = hitTempData.TotalWallCount;
			detailHit.ThroughPlayerCount = hitTempData.TotalPlayerCount;
			hitTempData.TotalPlayerCount++;
			impactList.Add(detailHit);
		}
	}

	private static bool CheckIsHitRoleWithNoPhysic(World world, HitTempData hitTempData, uint hitRoleEntityId, List<ImpactInfo> impactList, out Entity? targetEntity)
	{
		if (hitRoleEntityId == 0)
		{
			targetEntity = null;
			return false;
		}
		targetEntity = world.GetEntity(hitRoleEntityId);
		if (targetEntity == null)
		{
			return false;
		}
		if (!hitTempData.IsNeedCollierCheck(world, hitRoleEntityId, impactList))
		{
			return false;
		}
		return true;
	}

	private static bool HitSceneArticle(World world, IPhysicsService physic, ref ImpactInfo pForHit, ref HitTempData hitTempData, WeaponFireLogicInstantConfigData fireLogicInstant, ref List<ImpactInfo> impactList, ref float beenCausedDamage, bool withDamage, float forwardDelta = 0.01f, bool isSimulate = false)
	{
		LayerType actorLayer = pForHit.ActorLayer;
		if ((uint)(actorLayer - 3) <= 1u)
		{
			hitTempData.TotalWallCount++;
			if (withDamage)
			{
				hitTempData.nDamage = (int)math.ceil(hitTempData.nDamage);
				pForHit.Damage = 0f;
			}
			hitTempData.lastPenePos = hitTempData.forPos;
			impactList.Add(pForHit);
			hitTempData.Step();
			return true;
		}
		return false;
	}

	public static void CheckPreFireFlagCondition(Entity wpEntity, World world)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		BaseFireLogicComponent weaponCurrentFireLogic = GetWeaponCurrentFireLogic(wpEntity);
		if (weaponCurrentFireLogic == null)
		{
			return;
		}
		WeaponFireLogicData weaponFireLogicData = WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, weaponCurrentFireLogic.m_FireMode);
		if (weaponFireLogicData != null)
		{
			float currentMainStateElapseTime = wpEntity.GetComponent<WeaponFireStateLocalComponent, Game>().CurrentMainStateElapseTime;
			if (weaponFireLogicData.FireLogicData.FireInterval - currentMainStateElapseTime < weaponFireLogicData.FireLogicData.FirePreInputTime)
			{
				wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_PreFireFlag = true;
				wpEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
		}
	}

	public static void SetFireCountValue(Entity wpEntity, int fireCount)
	{
		wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts = fireCount;
		wpEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
	}

	public static void AddFireCountValue(Entity wpEntity)
	{
		AcInt acInt = wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts + 1;
		SetFireCountValue(wpEntity, acInt);
	}

	public static void SetFireCountPersistValue(Entity wpEntity, int fireCount)
	{
		wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCountPersist = fireCount;
		wpEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
	}

	public static void AddFireCountPersistValue(Entity wpEntity)
	{
		AcInt acInt = wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCountPersist + 1;
		SetFireCountPersistValue(wpEntity, acInt);
	}

	public static void SetFireCountNeverResetValue(World world, Entity wpEntity, Entity ownerPlayer, int fireCount)
	{
		if (ownerPlayer == null)
		{
			WeaponCurrentStateComponent component = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>();
			if (component == null)
			{
				return;
			}
			ownerPlayer = world.GetEntity(component.OwnerPlayerID);
		}
		if (ownerPlayer != null)
		{
			ownerPlayer.GetComponent<PlayerCombatComponent, Game>().m_FireCountNeverReset = fireCount;
			ownerPlayer.ModifyComponent<PlayerCombatComponent, Game>(1);
		}
	}

	public static void AddFireCountNeverResetValue(World world, Entity wpEntity)
	{
		WeaponCurrentStateComponent component = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity entity = world.GetEntity(component.OwnerEntityID);
		if (entity == null)
		{
			return;
		}
		Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		if (entity2 != null)
		{
			AcInt acInt = entity2.GetComponent<PlayerCombatComponent, Game>().m_FireCountNeverReset + 1;
			SetFireCountNeverResetValue(world, wpEntity, entity2, acInt);
			if (world.IsRunningDedicatedServer())
			{
				GameShootEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameShootEvent>();
				oneObject.EntityId = entity.ID;
				GameStatisEventUtil.AddEvent(world, oneObject);
			}
		}
	}

	public static int GetRandomWeaponFireTrackAssetId(World world, EWeaponUpperAdditiveStateType weaponUpperAdditiveState, uint weaponId, bool isTp, bool isSmoke, LRWeaponType lrWeaponType)
	{
		List<int> weaponFireTrackConfig = GetWeaponFireTrackConfig(world, weaponUpperAdditiveState, weaponId, isTp, isSmoke, lrWeaponType);
		if (weaponFireTrackConfig == null || weaponFireTrackConfig.Count == 0)
		{
			return 0;
		}
		int num = ImpactDecalUtil.VfxRandomCount[GameExportDefine.CurrentQuality];
		if (GameExportDefine.CurrentQuality == QualityForDevice.High || num > weaponFireTrackConfig.Count)
		{
			num = weaponFireTrackConfig.Count;
		}
		int num2 = RandomUtil.worldRandomInt(0, num);
		if (num2 < 0 || num2 >= weaponFireTrackConfig.Count)
		{
			num2 = 0;
		}
		return weaponFireTrackConfig[num2];
	}

	public static List<int> GetWeaponFireTrackConfig(World world, EWeaponUpperAdditiveStateType weaponUpperAdditiveState, uint weaponId, bool isTp, bool isSmoke, LRWeaponType lrWeaponType)
	{
		if (WeaponTypeUtil.WeaponHasScope(world, weaponId) && WeaponStateUtil.GetWeaponIsInGeneralAdsState(weaponUpperAdditiveState))
		{
			return GetWeaponDefaultFireTrackConfigScope(world, weaponId, isTp, isSmoke);
		}
		return GetWeaponDefaultFireTrackConfig(world, weaponId, isTp, isSmoke, lrWeaponType);
	}

	private static List<int> GetWeaponDefaultFireTrackConfig(World world, uint weaponId, bool isTp, bool isSmoke, LRWeaponType lrWeaponType)
	{
		uint num = 0u;
		if (isTp)
		{
			num++;
		}
		if (isSmoke)
		{
			num += 2;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData == null)
		{
			return null;
		}
		if (lrWeaponType == LRWeaponType.LeftWeapon)
		{
			switch (num)
			{
			case 0u:
				return weaponPersistenceConfigData.FireTrackFlashAssetsFPL;
			case 1u:
				return weaponPersistenceConfigData.FireTrackFlashAssetsTPL;
			case 2u:
				return weaponPersistenceConfigData.FireTrackSmokeAssetsFPL;
			case 3u:
				return weaponPersistenceConfigData.FireTrackSmokeAssetsTPL;
			}
		}
		else
		{
			switch (num)
			{
			case 0u:
				return weaponPersistenceConfigData.FireTrackFlashAssetsFP;
			case 1u:
				return weaponPersistenceConfigData.FireTrackFlashAssetsTP;
			case 2u:
				return weaponPersistenceConfigData.FireTrackSmokeAssetsFP;
			case 3u:
				return weaponPersistenceConfigData.FireTrackSmokeAssetsTP;
			}
		}
		return null;
	}

	private static List<int> GetWeaponDefaultFireTrackConfigScope(World world, uint weaponId, bool isTp, bool isSmoke)
	{
		uint num = 0u;
		if (isTp)
		{
			num++;
		}
		if (isSmoke)
		{
			num += 2;
		}
		WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantSniperData>(world, weaponId);
		if (weaponPersistenceConfigData == null)
		{
			return null;
		}
		return num switch
		{
			0u => weaponPersistenceConfigData.FireTrackFlashAssetsFPScope, 
			1u => weaponPersistenceConfigData.FireTrackFlashAssetsTPScope, 
			2u => weaponPersistenceConfigData.FireTrackSmokeAssetsFPScope, 
			3u => weaponPersistenceConfigData.FireTrackSmokeAssetsTPScope, 
			_ => null, 
		};
	}

	public static void FireConsumeAmmo_InstantAndBullet(World world, Entity wpEntity, Entity ownerEntity, BaseFireLogicComponent fireLogic)
	{
		ConsumeAmmo(world, ownerEntity, wpEntity, fireLogic);
	}

	public static bool CantReload(World world, Entity wpEntity)
	{
		return WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity, FireMode.First).CantReload;
	}

	public static float CalculateDistanceDamage(World world, uint weaponId, float originalDamage, float damageDistance, FireMode fireMode, out float distanceAttenuationCoeff)
	{
		distanceAttenuationCoeff = 1f;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (damageDistance > weaponPersistenceConfigData.WeaponRange)
		{
			return 0f;
		}
		float num = originalDamage;
		WeaponFireLogicData weaponFireLogicData = WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, fireMode);
		if (weaponFireLogicData == null || weaponFireLogicData.DamageDistanceDecayList == null || weaponFireLogicData.DamageDistanceDecayList.Count == 0)
		{
			return num;
		}
		int num2 = weaponFireLogicData.DamageDistanceDecayList.Count;
		for (int i = 0; i < weaponFireLogicData.DamageDistanceDecayList.Count; i++)
		{
			if (weaponFireLogicData.DamageDistanceDecayList[i].DistanceLimit > damageDistance)
			{
				num2 = i;
				break;
			}
		}
		if (num2 > 0)
		{
			distanceAttenuationCoeff = weaponFireLogicData.DamageDistanceDecayList[num2 - 1].DecayPercent;
			num *= distanceAttenuationCoeff;
		}
		return num;
	}

	public static bool OnSniperScopeClosingToFOV(ref float originFOV, float targetFOV, float fovChangeSpeed, float stateElapseTime)
	{
		if (math.abs(fovChangeSpeed) < 0.01f || stateElapseTime < 0.01f)
		{
			return true;
		}
		float num = math.abs(originFOV - targetFOV) / math.abs(fovChangeSpeed);
		originFOV = math.lerp(originFOV, targetFOV, math.clamp(stateElapseTime / num, 0f, 1f));
		if (math.abs(originFOV - targetFOV) < 0.01f)
		{
			return true;
		}
		return false;
	}

	public static float GetScopeFOV(World world, Entity wpEntity, EScopeMode newScopeMode)
	{
		float result = 45f;
		WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantSniperData>(world, wpEntity);
		PlayerPawnPersistenceConfig playerPawnPersistenceConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPlayerPawnPersistenceConfig.Get(0);
		switch (newScopeMode)
		{
		case EScopeMode.ScopeNot:
		case EScopeMode.ScopeDefault:
			result = playerPawnPersistenceConfig.CameraDefaultFOV;
			break;
		case EScopeMode.Scope1X:
			result = weaponPersistenceConfigData.SniperX1FOV;
			break;
		}
		return result;
	}

	public static void SetWeaponWorldFOV_Client(World world, Entity ownerEntity, Entity wpEntity, EScopeMode mirrorMode, bool isWorldFOV = true, float additive = 1f)
	{
		CameraControllerComponent component = ownerEntity.GetComponent<CameraControllerComponent, Game>();
		if (component != null)
		{
			float scopeFOV = GetScopeFOV(world, wpEntity, mirrorMode);
			if (isWorldFOV)
			{
				component.WorldCameraFoV = scopeFOV * additive;
			}
		}
	}
}
