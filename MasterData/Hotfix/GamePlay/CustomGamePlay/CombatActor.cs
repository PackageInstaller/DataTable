#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using GamePlay;
using cfg.common;

namespace CustomGamePlay;

public abstract class CombatActor : ICombatActor, ICombatBeAttackAble, IActorEventMsgChannel
{
	protected FSMComponent EntityFsmComponent;

	private IEntityActor _attachEntityActor;

	public const float MinDamageNum = 1f;

	public ApplyDamageInfo? ApplyDamageInfoCache;

	public EHitGroup LastHitGroup;

	public uint LastAttacker;

	public static int totalKillAddNotifyCount;

	public static int totalKillNotifyCount;

	public World AttachedWorld { get; protected set; }

	public Entity AttachedEntity { get; protected set; }

	protected IEntityActor AttachedEntityActor
	{
		get
		{
			if (_attachEntityActor == null)
			{
				_attachEntityActor = AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity);
			}
			if (_attachEntityActor == null)
			{
				Log.Error($"EntityCombatActor {AttachedEntity.ID} Get entity actor failed");
			}
			return _attachEntityActor;
		}
	}

	public CombatActor(World pWorld, Entity attachedEntity)
	{
		AttachedWorld = pWorld;
		AttachedEntity = attachedEntity;
	}

	public virtual void OnInitialize(params object[] args)
	{
		EntityFsmComponent = AttachedEntity.GetComponent<FSMComponent, Game>();
		if (EntityFsmComponent != null)
		{
			EntityFsmComponent.CustomFSM.SetStartState(EntityFsmComponent.CurrentState);
			EntityFsmComponent.CustomFSM.Init();
			EntityFsmComponent.OnRep_CurrentState.AddOnRepListener(OnRepEntityFsmStateChanged);
		}
		if (AttachedWorld.IsRunningClient())
		{
			RegisterActorEventChannel();
		}
	}

	public virtual void OnShutDown()
	{
		if (AttachedWorld.IsRunningClient())
		{
			UnRegisterActorEventChannel();
		}
		EntityFsmComponent?.OnRep_CurrentState.RemoveOnRepListener(OnRepEntityFsmStateChanged);
		EntityFsmComponent = null;
		AttachedEntity = null;
	}

	public virtual void OnNetExecute()
	{
	}

	public virtual void OnExecute()
	{
	}

	public virtual void OnMonoUpdate(float deltaTime)
	{
		if (EntityFsmComponent != null && EntityFsmComponent.CustomFSM != null)
		{
			EntityFsmComponent.CustomFSM.OnUpdate(deltaTime);
		}
	}

	public virtual bool IsAutonomousEntity()
	{
		return AttachedEntity.IsAutonomousEntity(AttachedWorld);
	}

	public virtual bool IsAutonomousEntity_NotAIBot()
	{
		if (!IsAIBot())
		{
			return IsAutonomousEntity();
		}
		return false;
	}

	public virtual bool IsAIBot()
	{
		return AttachedEntity.HasTag(35);
	}

	public virtual void OnRepEntityFsmStateChanged(byte oldstate, byte newstate)
	{
		if (EntityFsmComponent != null)
		{
			EntityFsmComponent.CustomFSM.RequestStateChange(newstate);
		}
	}

	public virtual void ChangedReplicationOwnerPlayerId(uint newOwnerPlayerId)
	{
		EntityReplicationDataComponent component = AttachedEntity.GetComponent<EntityReplicationDataComponent>();
		if (component != null)
		{
			component.ChangeBelongedPlayerId(AttachedEntity, newOwnerPlayerId);
			Log.Publish($"[OnRepEntityFsmStateChanged]ChangeBelongedPlayerId {newOwnerPlayerId} to AttachedEntity: {AttachedEntity.ID} EntityReplicationDataComponent");
		}
		else
		{
			Log.Error($"[OnRepEntityFsmStateChanged]Could not find entity {AttachedEntity.ID} EntityReplicationDataComponent");
		}
	}

	public void RegisterComponentAddEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.RegisterComponentAddEvent(componentIndex, addevent);
		}
	}

	public void RegisterComponentRemoveEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.RegisterComponentRemoveEvent(componentIndex, addevent);
		}
	}

	public void RegisterComponentModifyEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.RegisterComponentModifyEvent(componentIndex, addevent);
		}
	}

	public void UnRegisterComponentAddEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.UnRegisterComponentAddEvent(componentIndex, addevent);
		}
	}

	public void UnRegisterComponentRemoveEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.UnRegisterComponentRemoveEvent(componentIndex, addevent);
		}
	}

	public void UnRegisterComponentModifyEvent(int componentIndex, ComponentEvent addevent)
	{
		if (AttachedEntityActor != null)
		{
			AttachedEntityActor.ComponentEventHandler.UnRegisterComponentModifyEvent(componentIndex, addevent);
		}
	}

	public virtual float3 GetLogicPos()
	{
		return float3.zero;
	}

	public virtual quaternion GetLogicRotation()
	{
		return quaternion.identity;
	}

	public virtual float3 GetLogicForwardVector()
	{
		return float3.zero;
	}

	public virtual float3 GetLogicUpVector()
	{
		return float3.zero;
	}

	public virtual void PawnRespawn(float3 pos, float3 rotation)
	{
	}

	public virtual void PawnRefresh(float3 pos, float3 rotation)
	{
	}

	public virtual void PawnRespawn(PendingRespawnComponent pendingRespawnComp)
	{
	}

	public virtual void PawnTeleport(float3 pos, float3 rot)
	{
	}

	protected virtual void OnPawnRespawn()
	{
	}

	protected virtual void OnPawnRespawn(PendingRespawnComponent pendingRespawnComp)
	{
	}

	public virtual void DestroyImmediately()
	{
	}

	public void TakeDamage_Client(TakeDamageNotify damageInfo, bool isVisible)
	{
		IBeAttackAble beAttackAble = (IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity);
		if (beAttackAble == null)
		{
			return;
		}
		ApplyDamageInfo obj = GamePlayStaticUtils.CreateDamageInfoByDamageNotify(ref damageInfo);
		LastAttacker = obj.CasterEntityID;
		CheckDamageSoundEffect(obj);
		if (!isVisible)
		{
			if (obj.IsDamageKillEntity && !AttachedWorld.IsStandalone)
			{
				BroadCastEntityOnDeathEvent(obj);
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			return;
		}
		OnTakeDamage_Client(obj);
		beAttackAble.OnTakenDamageActor(obj);
		beAttackAble.OnTakenDamageActor_Client(obj);
		if (obj is ApplyPointDamageInfo applyPointDamageInfo)
		{
			OnTakePointDamage_Client(applyPointDamageInfo);
			beAttackAble.OnTakenPointDamageActor(applyPointDamageInfo);
		}
		else if (obj is ApplyRadialDamageInfo applyRadialDamageInfo)
		{
			OnTakeRadialDamage_Client(applyRadialDamageInfo);
			beAttackAble.OnTakenRadialDamageActor(applyRadialDamageInfo);
		}
		BroadCastEntityBeHitEvent(obj);
		BroadCastEntityBeHurtEvent(obj);
		if (obj.IsDamageKillEntity && !AttachedWorld.IsStandalone)
		{
			BroadCastEntityOnDeathEvent(obj);
		}
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}

	private void CheckDamageSoundEffect(ApplyDamageInfo damageNotify)
	{
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(AttachedWorld);
		if (cameraOwnerEntityID != damageNotify.CasterEntityID && cameraOwnerEntityID != damageNotify.TargetEntityID)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(damageNotify.CasterEntityID);
		if (entity != null && PawnUtil.IsRole(AttachedEntity))
		{
			if (damageNotify.DidBreakArmor)
			{
				AudioUtil.PostRoleBreakArmorEvent(AttachedWorld, AttachedEntity, entity);
			}
			if (damageNotify.IsDamageKillEntity)
			{
				AudioUtil.PostDeathEvent(AttachedWorld, AttachedEntity, entity);
			}
		}
	}

	private void TakeDamage_Server(ApplyDamageInfo damageInfo)
	{
		IBeAttackAble beAttackAble = (IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity);
		OnTakeDamage_Server(damageInfo);
		beAttackAble.OnTakenDamageActor(damageInfo);
		if (damageInfo is ApplyPointDamageInfo damageInfo2)
		{
			OnTakePointDamage_Server(damageInfo2);
		}
		else if (damageInfo is ApplyRadialDamageInfo damageInfo3)
		{
			OnTakeRadialDamage_Server(damageInfo3);
		}
		BroadCastEntityBeHitEvent(damageInfo);
		BroadCastEntityBeHurtEvent(damageInfo);
	}

	protected virtual void OnTakeDamage_Client(ApplyDamageInfo damageInfo)
	{
	}

	protected virtual void OnTakePointDamage_Client(ApplyPointDamageInfo damageInfo)
	{
	}

	protected virtual void OnTakeRadialDamage_Client(ApplyRadialDamageInfo damageInfo)
	{
	}

	protected virtual void OnTakeDamage_Server(ApplyDamageInfo damageInfo)
	{
	}

	protected virtual void OnTakePointDamage_Server(ApplyPointDamageInfo damageInfo)
	{
	}

	protected virtual void OnTakeRadialDamage_Server(ApplyRadialDamageInfo damageInfo)
	{
	}

	protected virtual void TakeDamage(ApplyDamageInfo takeDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent, Game>();
		World attachedWorld = AttachedWorld;
		if (component == null || !((float)takeDamageInfo.DamageNum.TotalDamageNum > 0f))
		{
			return;
		}
		if (GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.ImmuneDamageTimes) >= 0.01f)
		{
			GamePlayStaticUtils.ChangeProperty(AttachedWorld, AttachedEntity.ID, EPropertyEnum.ImmuneDamageTimes, -1f);
			takeDamageInfo.DamageNum.OverrideDamageNum(0f, 0f);
			damageSettlementContext.isImmume = 1;
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor);
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		float num4 = 1f;
		float num5 = 1f;
		List<BDRaisePropertyValue> list = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list2 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list3 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list4 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list5 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		if (takeDamageInfo.DamageTags != null && takeDamageInfo.DamageTags.Count > 0)
		{
			obj.Initialize(takeDamageInfo.DamageTags.Count);
			obj.AddTagListToContainer(AttachedWorld, takeDamageInfo.DamageTags);
		}
		if (damageSettlementContext.shouldApplySettlementRates)
		{
			num *= 1f + GamePlayStaticUtils.GetFinalPropertyValue(attachedWorld, takeDamageInfo.CasterEntityID, EPropertyEnum.ArmorDamageRate, obj, list);
			num3 *= 1f + GamePlayStaticUtils.GetFinalPropertyValue(attachedWorld, takeDamageInfo.CasterEntityID, EPropertyEnum.HealthDamageRate, obj, list3);
		}
		if (takeDamageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			Entity entity = attachedWorld.GetEntity(applyPointDamageInfo.WeaponEntityId);
			if (entity == null || !WeaponUtil.IsWeaponEntity(attachedWorld, entity))
			{
				num2 = 1f;
			}
			else if (finalPropertyValue > 0f)
			{
				num2 = WeaponUtil.GetDamageArmorScale(attachedWorld, entity, takeDamageInfo.CasterEntityID, list2, obj);
			}
		}
		num4 = GamePlayStaticUtils.GetFinalPropertyValue(attachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.ArmorDamageReductionRate, obj, list4);
		num5 = GamePlayStaticUtils.GetFinalPropertyValue(attachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.HealthDamageReductionRate, obj, list5);
		if (num < 0.01f)
		{
			num = 0.01f;
		}
		if (num3 < 0.01f)
		{
			num3 = 0.01f;
		}
		if (num2 < 0.01f)
		{
			num2 = 0.01f;
		}
		if (num4 < -0.99f)
		{
			num4 = -0.99f;
		}
		if (num5 < -0.99f)
		{
			num5 = -0.99f;
		}
		takeDamageInfo.WeaponArmorApplyCoe = num2;
		damageSettlementContext.armorDamageRate = num;
		damageSettlementContext.healthDamageRate = num3;
		damageSettlementContext.weaponArmorDamageRate = num2;
		damageSettlementContext.armorDamageReductionRate = 1f / (1f + num4);
		damageSettlementContext.healthDamageReductionRate = 1f / (1f + num5);
		float num6 = takeDamageInfo.DamageNum.NormalDamageNum;
		float num7 = takeDamageInfo.DamageNum.PenetrateArmorDamageNum;
		float num8 = 0f;
		float num9 = 0f;
		float num10 = num7;
		if (finalPropertyValue > 0f)
		{
			float num11 = finalPropertyValue / num / num2 * (1f + num4);
			if (num11 >= num6)
			{
				num8 = num6;
				num6 = 0f;
				GamePlayStaticUtils.CalculateBDRaise(num8, list, takeDamageInfo);
				num8 *= num;
				GamePlayStaticUtils.CalculateBDRaise(num8, list2, takeDamageInfo);
				num8 *= num2;
				float num12 = num8;
				num8 *= 1f / (1f + num4);
				GamePlayStaticUtils.CalculateBDRaise_Apportion(num8 - num12, list4, num4, takeDamageInfo);
				num8 = -1f * component.ChangeOriginValue(AttachedWorld, EPropertyEnum.Armor, -1f * num8);
				num8 = (damageSettlementContext.FinalDamageArmor = math.max(0f, num8));
			}
			else
			{
				num8 = num11;
				num6 -= num11;
				GamePlayStaticUtils.CalculateBDRaise(num8, list, takeDamageInfo);
				num8 *= num;
				GamePlayStaticUtils.CalculateBDRaise(num8, list2, takeDamageInfo);
				num8 *= num2;
				float num13 = num8;
				num8 *= 1f / (1f + num4);
				GamePlayStaticUtils.CalculateBDRaise_Apportion(num8 - num13, list4, num4, takeDamageInfo);
				num8 = -1f * component.ChangeOriginValue(AttachedWorld, EPropertyEnum.Armor, -1f * finalPropertyValue);
				num8 = math.max(0f, num8);
				damageSettlementContext.FinalDamageArmor = finalPropertyValue;
			}
		}
		num9 = num6;
		float num14 = num9 + num10;
		if (num14 > 0f && GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.ImmuneHPDamageTimes) >= 0.01f)
		{
			GamePlayStaticUtils.ChangeProperty(AttachedWorld, AttachedEntity.ID, EPropertyEnum.ImmuneHPDamageTimes, -1f);
			damageSettlementContext.isHealthImmume = 1;
			num14 = 0f;
			num9 = 0f;
			num10 = 0f;
		}
		if (num14 > 0f)
		{
			GamePlayStaticUtils.CalculateBDRaise(num9, list3, takeDamageInfo);
			num9 *= num3;
			float num15 = num9;
			num9 *= 1f / (1f + num5);
			GamePlayStaticUtils.CalculateBDRaise_Apportion(num9 - num15, list5, num5, takeDamageInfo);
			GamePlayStaticUtils.CalculateBDRaise(num10, list3, takeDamageInfo);
			num10 *= num3;
			float num16 = num10;
			num10 *= 1f / (1f + num5);
			GamePlayStaticUtils.CalculateBDRaise_Apportion(num10 - num16, list5, num5, takeDamageInfo);
			float num17 = num9 + num10;
			float y = -1f * component.ChangeOriginValue(AttachedWorld, EPropertyEnum.Health, -1f * num17);
			y = math.max(0f, y);
			num9 *= y / num17;
			num10 *= y / num17;
		}
		takeDamageInfo.DamageNum.OverrideDamageNum(num10, num8 + num9);
		damageSettlementContext.FinalDamageArmor = num8;
		damageSettlementContext.FinalDamageHealth = num10 + num9;
		damageSettlementContext.FinalDamage = takeDamageInfo.DamageNum;
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list3);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list2);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list4);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list5);
	}

	protected virtual bool ApplyLocalizedDamage(ApplyDamageInfo takeDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		EFireColliderHardness eFireColliderHardness = HitTypeMask.HasAnyBodyPart(takeDamageInfo.HitTypeMask);
		if (eFireColliderHardness != EFireColliderHardness.None)
		{
			EPropertyEnum ePropertyEnum = EPropertyEnum.None;
			BodyPartStruct bodyPartStruct;
			if (takeDamageInfo.HitBodyPartID > 0 && eFireColliderHardness == EFireColliderHardness.NormalPart)
			{
				BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(AttachedWorld).GetBodyPartConfig(takeDamageInfo.HitBodyPartID);
				if (bodyPartConfig != null)
				{
					ePropertyEnum = (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum);
				}
			}
			else if (HitTypeMask.TryGetBodyPartStruct(eFireColliderHardness, out bodyPartStruct))
			{
				ePropertyEnum = bodyPartStruct.HealthProperty;
			}
			if (ePropertyEnum != EPropertyEnum.None)
			{
				PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent, Game>();
				if (component.PropertyDictionary.ContainsKey(ePropertyEnum))
				{
					float num = takeDamageInfo.DamageNum.NormalDamageNum;
					float num2 = GamePlayStaticUtils.ApplyPropertyModifier(AttachedWorld, EPropertyEnum.BodyPartDamageCoe, num, takeDamageInfo.CasterEntityID);
					num2 = -1f * component.ChangeOriginValue(AttachedWorld, ePropertyEnum, -1f * num2);
					num2 = math.max(0f, num2);
					takeDamageInfo.DamageNum.OverrideDamageNum(0f, num2);
					damageSettlementContext.isPartDamage = 1;
					damageSettlementContext.partEnum = (int)ePropertyEnum;
					damageSettlementContext.partFix = num2 - num;
					damageSettlementContext.FinalDamage = num2;
					if (eFireColliderHardness != EFireColliderHardness.Extra)
					{
						return eFireColliderHardness == EFireColliderHardness.NormalPart;
					}
					return true;
				}
			}
		}
		return false;
	}

	protected virtual void ApplyHealthDependentLimbDestruction(World world)
	{
	}

	public void CacheApplyDamageInfo(ApplyDamageInfo? applyDamageInfo)
	{
		ApplyDamageInfoCache = applyDamageInfo;
	}

	public void ResetCacheApplyDamageInfo()
	{
		ApplyDamageInfoCache = null;
	}

	public ApplyDamageInfo? GetCacheApplyDamageInfo()
	{
		if (ApplyDamageInfoCache == null)
		{
			Log.Error("You try to get ApplyDamageInfoCache but it is null,Please Check");
		}
		return ApplyDamageInfoCache;
	}

	public virtual bool CanTakeDamageNow(World world, Entity entity, ref DamageSettlementContext damageSettlementContext)
	{
		if (!entity.HasTag(36))
		{
			entity.HasTag(1006);
			return false;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (entity.HasTag(17))
		{
			return false;
		}
		if (GamePlayStaticUtils.IsInStatusEffect(world, entity.ID, EStatusEffectType.Invincible))
		{
			damageSettlementContext.isImmume = 1;
			return false;
		}
		return component.GetOriginValue(world, EPropertyEnum.Health) > 0f;
	}

	public virtual void CalcFinalDamage(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		if (damageInfo.DamageTags != null && damageInfo.DamageTags.Count > 0)
		{
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.Initialize(damageInfo.DamageTags.Count);
			obj.AddTagListToContainer(world, damageInfo.DamageTags);
			damageInfo.DamageNum.TotalDamageNum = GamePlayStaticUtils.GetModifyDamageNumByTag(world, damageInfo.TargetEntityID, obj, damageInfo.DamageNum.TotalDamageNum, 1);
			damageInfo.DamageNum.TotalDamageNum = GamePlayStaticUtils.GetModifyDamageNumByTag(world, damageInfo.CasterEntityID, obj, damageInfo.DamageNum.TotalDamageNum);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.PenetrateDamagePercent);
		float num = (float)damageInfo.DamageNum.TotalDamageNum * finalPropertyValue;
		damageInfo.DamageNum.PenetrateArmorDamageNum = num;
		damageInfo.DamageNum.NormalDamageNum = (float)damageInfo.DamageNum.TotalDamageNum - num;
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component != null)
		{
			damageInfo.HitTypeMask = HitTypeMask.GetSpecificPartsDamageType(component.BodyPartConfig, damageInfo.HitTypeMask);
		}
		GamePlayStaticUtils.CalFinalDamageByTypeAndAttribute(world, damageInfo, ref damageSettlementContext);
		damageInfo.DamageNum.TotalDamageNum = (float)damageInfo.DamageNum.NormalDamageNum + (float)damageInfo.DamageNum.PenetrateArmorDamageNum;
		if ((float)damageInfo.DamageNum.TotalDamageNum <= 1f)
		{
			damageInfo.DamageNum.TotalDamageNum = 1f;
			if ((float)damageInfo.DamageNum.NormalDamageNum > 0.0001f)
			{
				damageInfo.DamageNum.NormalDamageNum = 1f;
			}
			else if ((float)damageInfo.DamageNum.PenetrateArmorDamageNum > 0.0001f)
			{
				damageInfo.DamageNum.PenetrateArmorDamageNum = 1f;
			}
		}
		damageSettlementContext.penetrateArmorDamagePercent = finalPropertyValue;
		damageSettlementContext.FinalCalculateDamage = damageInfo.DamageNum.TotalDamageNum;
	}

	public virtual void ApplyFinalDamage(ApplyDamageInfo takeDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		bool flag = false;
		bool flag2 = CheckDeath(takeDamageInfo);
		if (GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, AttachedEntity.ID, EStatusEffectType.ImmuneDamage))
		{
			takeDamageInfo.DamageNum.OverrideDamageNum(0f, 0f);
			damageSettlementContext.isImmume = 1;
		}
		else if (!ApplyLocalizedDamage(takeDamageInfo, ref damageSettlementContext))
		{
			TakeDamage(takeDamageInfo, ref damageSettlementContext);
			if (takeDamageInfo.HitBodyPartID <= 0)
			{
				flag = true;
			}
		}
		TakeDamage_Server(takeDamageInfo);
		if (CheckDeath(takeDamageInfo) && !flag2)
		{
			takeDamageInfo.IsDamageKillEntity = true;
			flag = false;
		}
		AfterCheckDeath(takeDamageInfo);
		if (flag)
		{
			ApplyHealthDependentLimbDestruction(AttachedWorld);
		}
	}

	public virtual bool CanBreakArmor(ApplyDamageInfo takeDamageInfo)
	{
		if ((float)takeDamageInfo.DamageNum.TotalDamageNum >= GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.Armor))
		{
			return true;
		}
		return false;
	}

	public virtual bool CanKillEntity(ApplyDamageInfo takeDamageInfo)
	{
		if ((float)takeDamageInfo.DamageNum.PenetrateArmorDamageNum >= GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.Health))
		{
			return true;
		}
		if ((float)takeDamageInfo.DamageNum.TotalDamageNum >= GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.Health) + GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, takeDamageInfo.TargetEntityID, EPropertyEnum.Armor))
		{
			return true;
		}
		return false;
	}

	protected virtual bool CheckDeath(ApplyDamageInfo takeDamageInfo)
	{
		return AttachedEntity.GetComponent<PropertyComponent, Game>().GetOriginValue(AttachedWorld, EPropertyEnum.Health) <= 0.0001f;
	}

	protected virtual void AfterCheckDeath(ApplyDamageInfo takeDamageInfo)
	{
	}

	public void KillActorImmediately(EntityDeathType deathType = EntityDeathType.SilentRemove, bool isFromGM = false)
	{
		if (!AttachedWorld.IsRunningDedicatedServer())
		{
			Log.Warning("尝试在非代理服务器上令Actor死亡，请检查逻辑");
			return;
		}
		EntityDeathBroadData broadData = new EntityDeathBroadData
		{
			DeadEntityId = AttachedEntity.ID,
			KillerEntityId = 0u,
			DeathType = deathType,
			HitGroup = EHitGroup.Default,
			HitFromDir = float3.zero,
			DamageValue = 0f
		};
		Killed_Server(broadData);
	}

	public void KillActorImmediately(EntityDeathBroadData broadData)
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			Killed_Server(broadData);
		}
	}

	public void KilledByDamage(ApplyDamageInfo takeDamageInfo)
	{
		if (!AttachedEntity.HasTag(17))
		{
			OnDeadCommanArgs oneObject = CommonObjectPool.Instance().GetOneObject<OnDeadCommanArgs>();
			oneObject.CurApplyDamageInfo = takeDamageInfo;
			PassiveSkillUtils.DoCommand(AttachedWorld, AttachedEntity.ID, takeDamageInfo.CasterEntityID, CommandID.ECauseDead, oneObject);
			BroadCastEntityOnDeathEvent(takeDamageInfo);
			KillStatisEvent oneObject2 = CommonObjectPool.Instance().GetOneObject<KillStatisEvent>();
			oneObject2.AttackerEntityID = takeDamageInfo.CasterEntityID;
			oneObject2.CasualtyEntityID = takeDamageInfo.TargetEntityID;
			oneObject2.AttackerGroupID = (uint)takeDamageInfo.CasterCamp;
			oneObject2.HatredEntityID = takeDamageInfo.HatredEntityID;
			oneObject2.IsWeaponKill = takeDamageInfo.DamageWay == EDamageWay.RayBullet;
			EHitGroup hitGroup = EHitGroup.Default;
			float3 float5 = float3.zero;
			if (takeDamageInfo is ApplyPointDamageInfo applyPointDamageInfo)
			{
				float5 = applyPointDamageInfo.HitFromDir;
				EHitGroup eHitGroup = (oneObject2.HitGroup = applyPointDamageInfo.HitGroup);
				hitGroup = eHitGroup;
			}
			if (takeDamageInfo is ApplyRadialDamageInfo applyRadialDamageInfo)
			{
				float5 = applyRadialDamageInfo.RadialCenterPoint - applyRadialDamageInfo.HitPos;
				math.normalizesafe(float5, float3.zero);
			}
			if (PawnUtil.IsMonster(AttachedEntity) && PawnUtil.IsRolePawn(AttachedWorld.GetEntity(oneObject2.AttackerEntityID)))
			{
				int exp = PawnUtil.GetExp(AttachedEntity);
				PawnUtil.AddCurrency(AttachedWorld, oneObject2.AttackerEntityID, exp);
			}
			GameStatisEventUtil.AddEvent(AttachedWorld, oneObject2);
			EntityDeathBroadData broadData = new EntityDeathBroadData
			{
				DeadEntityId = AttachedEntity.ID,
				KillerEntityId = takeDamageInfo.CasterEntityID,
				DeathType = EntityDeathType.NormalKill,
				HitFromDir = float5,
				DamageValue = takeDamageInfo.DamageNum,
				HitGroup = hitGroup
			};
			Killed_Server(broadData);
		}
	}

	private void Killed_Server(EntityDeathBroadData _broadData)
	{
		totalKillNotifyCount++;
		if (!AttachedEntity.HasTag(17))
		{
			if ((PawnUtil.IsMonster(AttachedEntity) || PawnUtil.IsRolePawn(AttachedEntity)) && (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone))
			{
				MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
				oneObject.Init(4);
				PassiveSkillUtils.DoCommand(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
			}
			AttachedEntity.AddTag(17);
			FKillNotifyInfo killNotifyInfo = new FKillNotifyInfo
			{
				TargetEntityID = AttachedEntity.ID,
				DeathType = _broadData.DeathType,
				KillerEntityId = _broadData.KillerEntityId,
				HitFromDir = _broadData.HitFromDir,
				DamageValue = _broadData.DamageValue,
				HitGroup = _broadData.HitGroup
			};
			BattleKillNotifyKeyMsg oneObject2 = CommonObjectPool.Instance().GetOneObject<BattleKillNotifyKeyMsg>();
			oneObject2.KillNotifyInfo = killNotifyInfo;
			OnKilled_Server(_broadData, oneObject2);
			totalKillAddNotifyCount++;
			BattleKeyInfoUtils.AddBattleKeyInfoNotify(AttachedWorld, oneObject2);
		}
	}

	public void Killed_Client(BattleKillNotifyKeyMsg msg)
	{
		AttachedEntity.AddTag(17);
		OnKilled_Client(msg);
	}

	public virtual void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg)
	{
	}

	public virtual void OnKilled_Client(BattleKillNotifyKeyMsg msg)
	{
	}

	public bool CanTakeHealNow()
	{
		if (AttachedEntity.GetComponent<PropertyComponent, Game>() == null)
		{
			return false;
		}
		if (AttachedEntity.HasTag(17))
		{
			return false;
		}
		return true;
	}

	public void ApplyFinalHeal(ApplyHealInfo applyHealInfo)
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent, Game>();
		if (component != null)
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health);
			component.ChangeOriginValue(AttachedWorld, EPropertyEnum.Health, applyHealInfo.HealNum.HealthNum);
			float num = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health) - finalPropertyValue;
			float num2 = applyHealInfo.HealNum.ArmorNum;
			if (applyHealInfo.IsOverHealToArmor)
			{
				num2 += math.max(0f, (float)applyHealInfo.HealNum.HealthNum - num);
			}
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor);
			component.ChangeOriginValue(AttachedWorld, EPropertyEnum.Armor, num2);
			float num3 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor) - finalPropertyValue2;
			FHealNum realHealNum = new FHealNum
			{
				HealthNum = num,
				ArmorNum = num3
			};
			applyHealInfo.RealHealNum = realHealNum;
		}
	}

	public virtual int GetKillScore()
	{
		return 0;
	}

	public virtual int GetKillCoinScore(bool _fullScore = true)
	{
		return 0;
	}

	public virtual int GetAssCoinScore()
	{
		return 0;
	}

	public virtual int GetKillBossProgress()
	{
		return 0;
	}

	public virtual bool TryGetFireBodyPartID(string colliderName, out int bodyPartID)
	{
		bodyPartID = 0;
		return false;
	}

	public virtual bool IsAttackableToAoe()
	{
		return AttachedEntity.HasTag(36);
	}

	public virtual bool IsBlockAoeCheck()
	{
		return true;
	}

	private void BroadCastEntityBeHitEvent(ApplyDamageInfo damageInfo)
	{
		FBattleOnBeHitMD args = new FBattleOnBeHitMD
		{
			CasterID = damageInfo.CasterEntityID,
			SelfID = damageInfo.TargetEntityID
		};
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9001u, AttachedEntity.ID, args);
	}

	private void BroadCastEntityBeHurtEvent(ApplyDamageInfo damageInfo)
	{
		FBattleBeHurtMD args = new FBattleBeHurtMD
		{
			CasterID = damageInfo.CasterEntityID,
			SelfID = damageInfo.TargetEntityID,
			DamageInfo = damageInfo
		};
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9005u, AttachedEntity.ID, args);
	}

	private void BroadCastEntityOnDeathEvent(ApplyDamageInfo damageInfo)
	{
		FBattleOnDeath args = new FBattleOnDeath
		{
			CasterID = damageInfo.CasterEntityID,
			SelfID = damageInfo.TargetEntityID,
			DamageInfo = damageInfo
		};
		IMessageSystem service = AttachedWorld.GetService<IMessageSystem>("MessageService");
		service.DoBroadCast(9002u, AttachedEntity.ID, args);
		Entity entity = AttachedWorld.GetEntity(damageInfo.TargetEntityID);
		if (entity != null && entity.HasTag(1002))
		{
			service.DoBroadCast(9009u, AttachedEntity.ID, args);
		}
	}

	public void RegisterActorEventChannel()
	{
		AttachedWorld.GetSingletonComponent<GameComponent>().Game.RegisterActorEventChannel(AttachedEntity.ID, this);
	}

	public void UnRegisterActorEventChannel()
	{
		AttachedWorld.GetSingletonComponent<GameComponent>().Game.UnRegisterActorEventChannel(AttachedEntity.ID, this);
	}

	public void DispatchChannelReliableEvent(BaseActorRemoteEvent msg)
	{
		OnRemoteActorEvent(msg);
	}

	private void OnRemoteActorEvent(BaseActorRemoteEvent cmd)
	{
		ProcessRemoteActorEvent(cmd);
	}

	protected virtual void ProcessRemoteActorEvent(BaseActorRemoteEvent cmd)
	{
		switch ((EventCmdType)cmd.CmdType)
		{
		case EventCmdType.CreateLaser:
			CreateLaserNotify((ActorRemoteEvent_CreateLaser)cmd);
			break;
		case EventCmdType.BackPackChangeNotify:
			BackPackChangeNotify((ActorRemoteEvent_BackPackChangeEvent)cmd);
			break;
		case EventCmdType.EnergyBarTriggerNotify:
			EnergyBarTriggerNotify((ActorRemoteEvent_EnergyBarTriggerNotify)cmd);
			break;
		case EventCmdType.SafeAreaTagNotify:
			SafeAreaTagNotify((ActorRemoteEvent_SafeAreaTagNotify)cmd);
			break;
		case EventCmdType.RespawnNotify:
			RespawnNotify((ActorRemoteEvent_RespawnNotify)cmd);
			break;
		case EventCmdType.ItemBagNotifyMsg:
			ItemBagNotify((ActorRemoteEvent_ItemBagNotify)cmd);
			break;
		case EventCmdType.CreateEffectNotify:
			CreateEffectNotify((ActorRemoteEvent_CreateEffectNotify)cmd);
			break;
		case EventCmdType.RoleRescueNotify:
			RoleRescueNotify((ActorRemoteEvent_RoleRescueNotify)cmd);
			break;
		case EventCmdType.PlayerRespawnByHelpNotify:
			PlayerRespawnByHelpNotify((ActorRemoteEvent_PlayerRespawnByHelpNotify)cmd);
			break;
		case EventCmdType.AbilityInfoNotify:
			AbilityInfoNotify((ActorRemoteEvent_SendAbilityInfoNotify)cmd);
			break;
		case EventCmdType.KillNotify:
		case EventCmdType.SliderIconCreate:
		case EventCmdType.SkillNotify:
		case EventCmdType.CreateBullet:
		case EventCmdType.CreateBuffNotify:
		case EventCmdType.RemoveBuffNotify:
		case EventCmdType.ChangeGamePlayTagNotify:
		case EventCmdType.ChangePropertyNotify:
			break;
		}
	}

	private void EnergyBarTriggerNotify(ActorRemoteEvent_EnergyBarTriggerNotify triggerNotify)
	{
		if (AttachedEntity.GetComponent<EnergyProgressComponent>() == null)
		{
			Log.Error(string.Format("[AI][Monster]EntityId: {0} 同步能量条信息时，无法获取{1}", AttachedEntity.ID, "EnergyProgressComponent"));
		}
	}

	private void CreateLaserNotify(ActorRemoteEvent_CreateLaser eventCreateLaser)
	{
		if (eventCreateLaser == null)
		{
			return;
		}
		foreach (CreateLaserNotify createLaserNotify in eventCreateLaser.CreateLaserNotifies)
		{
			if (createLaserNotify.NetOwnerID == AttachedWorld.GetSingletonComponent<ReplicatedSessionComponent>().PlayerId)
			{
				continue;
			}
			Entity entity = LaserUtils.OnNotifySpawnClientLaser_Client(AttachedWorld, createLaserNotify.startPoint, createLaserNotify.endPoint, createLaserNotify.casterID, createLaserNotify.ownerID, createLaserNotify.laserID);
			if (entity != null)
			{
				if (createLaserNotify.NetOwnerID != 0)
				{
					entity.GetComponent<LaserDataComponent>().NetOwnerID = createLaserNotify.NetOwnerID;
				}
				else
				{
					Log.Error("模拟端创建ClientOnly类型的Laser，但是下行传入的NetOwnerID为空，请检查");
				}
			}
		}
	}

	private void BackPackChangeNotify(ActorRemoteEvent_BackPackChangeEvent notify)
	{
		BackPackUtils.ClientReceiveChangeBackPackNotify(AttachedWorld, AttachedEntity.ID, notify.BackPackItemType, notify.itemId, notify.ChangeNum, notify.CurNum);
		AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40042u);
		if (notify.IsCommunity && notify.ChangeNum < 0 && notify.useCommunityPlayerId == notify.PlayerId)
		{
			int arg = 324;
			AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40041u, arg, notify.PlayerId, notify.itemId);
		}
		int itemNum = BackPackUtils.GetItemNum(AttachedWorld, AttachedEntity.ID, notify.itemId);
		FEnterBackPackInfo arg2 = new FEnterBackPackInfo
		{
			targetEntityId = AttachedEntity.ID,
			oldNum = itemNum - notify.ChangeNum,
			newNum = itemNum,
			itemID = notify.itemId,
			enterBackPackWay = notify.EnterBackPackWay
		};
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9006u, arg2);
	}

	private void SafeAreaTagNotify(ActorRemoteEvent_SafeAreaTagNotify _notify)
	{
		Entity entity = AttachedWorld.GetEntity(_notify.roleEntityId);
		if (entity != null)
		{
			if (_notify.isAdd)
			{
				entity.AddTag(39);
			}
			else
			{
				entity.RemoveTag(39);
			}
			AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40010u);
		}
	}

	private void RespawnNotify(ActorRemoteEvent_RespawnNotify respawnNotifyEvent)
	{
		OnPawnRespawn();
	}

	private void ItemBagNotify(ActorRemoteEvent_ItemBagNotify eventNotify)
	{
		Entity entity = AttachedWorld.GetEntity(AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		ItemsBagComponent component = entity.GetComponent<ItemsBagComponent, Game>();
		if (component == null)
		{
			Log.Error($"[ItemBag] ConsumeItem entity {entity.ID} roleEntity:{AttachedEntity.ID} ItemsBagComponent is null ");
			return;
		}
		List<ItemData> list = new List<ItemData>();
		VersionList<ItemData> itemsBag = component.ItemsBag;
		for (int i = 0; i < eventNotify.ItemDatas.Count; i++)
		{
			bool flag = false;
			ItemData itemData = eventNotify.ItemDatas.get_Item(i);
			for (int j = 0; j < itemsBag.Count; j++)
			{
				if (itemsBag.get_Item(j)._itemId == itemData._itemId)
				{
					flag = true;
					ItemData value = itemsBag.get_Item(j);
					list.Add(new ItemData(value._itemId, itemData._num, value._num));
					value._num = itemData._num;
					itemsBag.set_Item(j, value);
				}
			}
			if (!flag)
			{
				list.Add(new ItemData(itemData._itemId, itemData._num, -9999));
			}
		}
		if (list.Count > 0)
		{
			foreach (ItemData item in list)
			{
				if (item._oldNum == -9999)
				{
					itemsBag.Add(new ItemData(item._itemId, item._num));
				}
			}
		}
		if (!IsAutonomousEntity() || eventNotify.PopupMsgTextEnable <= 0)
		{
			return;
		}
		foreach (ItemData item2 in list)
		{
			if (item2._oldNum == -9999 || item2._num > item2._oldNum)
			{
				FEnterBackPackInfo arg = new FEnterBackPackInfo
				{
					targetEntityId = entity.ID,
					oldNum = item2._oldNum,
					newNum = item2._num,
					itemID = (int)item2._itemId,
					enterBackPackWay = EEnterBackPackWay.None
				};
				AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9006u, arg);
			}
		}
	}

	private void CreateEffectNotify(ActorRemoteEvent_CreateEffectNotify eventNotify)
	{
		for (int i = 0; i < eventNotify.notifyList.Count; i++)
		{
			ServerNotifyClientCreateEffect serverNotifyClientCreateEffect = eventNotify.notifyList.get_Item(i);
			Entity entity = AttachedWorld.GetEntity(serverNotifyClientCreateEffect.TargetEntityId);
			if (entity == null)
			{
				Log.Error($"[CombatActor]  CreateEffectNotify targetEntity == null,{serverNotifyClientCreateEffect.TargetEntityId}");
				break;
			}
			IBasePawnActor entityActor = AttachedWorld.GetEntityActor<IBasePawnActor>(entity);
			if (entityActor == null)
			{
				Log.Warning($"[Effect]Entity{serverNotifyClientCreateEffect.TargetEntityId} does not have IBasePawnActor implement,AttachEffect to EntityActor,Please Check");
				continue;
			}
			string socketNameByIndex = GamePlayStaticUtils.GetSocketNameByIndex(AttachedWorld, serverNotifyClientCreateEffect.SocketNameIndex);
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = float3.zero;
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = serverNotifyClientCreateEffect.TargetEntityId;
			oneObject.SpawnerEntityId = serverNotifyClientCreateEffect.TargetEntityId;
			oneObject.Scale = serverNotifyClientCreateEffect.Scale;
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = serverNotifyClientCreateEffect.EffectIndex;
			oneObject.SocketName = socketNameByIndex;
			entityActor.AttachEffectTo(oneObject);
		}
	}

	private void RoleRescueNotify(ActorRemoteEvent_RoleRescueNotify notify)
	{
		Entity entity = AttachedWorld.GetEntity(notify.RoleId);
		if (entity != null)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40020u, entity.ID, notify.RescuedNeedIconNum, false);
			Log.Publish($"[Respwn]:RoleRescueNotify,RoleId:{notify.RoleId},RescuedNeedIconNum:{notify.RescuedNeedIconNum}");
		}
	}

	private void PlayerRespawnByHelpNotify(ActorRemoteEvent_PlayerRespawnByHelpNotify notify)
	{
		Entity entity = AttachedWorld.GetEntity(notify.RoleId);
		uint rescuedNeedIconNum = notify.RescuedNeedIconNum;
		if (entity != null)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40021u, entity.ID, rescuedNeedIconNum, notify.RespawnByHelpSuccess, false);
			Log.Publish($"[Respwn]:PlayerRespawnByHelpNotify,RoleId:{notify.RoleId},RescuedNeedIconNum:{notify.RescuedNeedIconNum},RespawnByHelpSuccess:{notify.RespawnByHelpSuccess}");
		}
	}

	private void AbilityInfoNotify(ActorRemoteEvent_SendAbilityInfoNotify notify)
	{
		Entity entity = AttachedWorld.GetEntity(notify.targetEntityID);
		if (entity == null || (notify.IsAutonomousIgnore && entity.IsAutonomousEntity(AttachedWorld)))
		{
			return;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null)
		{
			return;
		}
		switch (notify.AbilityOperation)
		{
		case EAbilityOperation.Trigger:
		{
			if (component.AbilityCompData.AbilityDic.TryGetValue(notify.AbilityID, out IAbilityCore value4) && value4 is IAbilitySync abilitySync4)
			{
				abilitySync4.ClientActiveAbilityByReceiveNotify(ref notify.AbilityActiveReasonParam, notify);
			}
			break;
		}
		case EAbilityOperation.Cancel:
		{
			if (component.AbilityCompData.AbilityDic.TryGetValue(notify.AbilityID, out IAbilityCore value3) && value3 is IAbilitySync abilitySync3)
			{
				abilitySync3.ClientCancelAbilityByReceiveNotify();
			}
			break;
		}
		case EAbilityOperation.Add:
			AbilityUtils.AddAbilityToEntityClientNotify(AttachedWorld, notify.targetEntityID, notify.CasterEntityID, notify.AbilityID, notify.AbilityLevel);
			break;
		case EAbilityOperation.Remove:
			AbilityUtils.RemoveAbilityFromEntityClientNotify(AttachedWorld, notify.targetEntityID, notify.CasterEntityID, notify.AbilityID);
			break;
		case EAbilityOperation.TriggerFailed:
		{
			if (component.AbilityCompData.AbilityDic.TryGetValue(notify.AbilityID, out IAbilityCore value2) && value2 is IAbilitySync abilitySync2)
			{
				abilitySync2.ClientTriggerAbilityFailedByReceiveNotify(notify);
			}
			break;
		}
		case EAbilityOperation.PhaseChange:
		{
			if (component.AbilityCompData.AbilityDic.TryGetValue(notify.AbilityID, out IAbilityCore value) && value is IAbilitySync abilitySync)
			{
				abilitySync.OtherClientHandlePhaseChangeNotify(notify);
			}
			break;
		}
		}
	}
}
