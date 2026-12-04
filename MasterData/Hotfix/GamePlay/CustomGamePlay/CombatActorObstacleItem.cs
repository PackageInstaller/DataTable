using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorObstacleItem : CombatActor, ITeamAgentGetter
{
	private ObstacleItemInfoComponent m_ObstacleItemInfoComponent;

	public ObstacleItemInfoComponent ObstacleItemInfoComponent => m_ObstacleItemInfoComponent;

	public CombatActorObstacleItem(World world, Entity attachedEntity)
		: base(world, attachedEntity)
	{
	}

	public override void OnInitialize(params object[] args)
	{
		ObstacleItemNetDataComponent component = AttachedEntity.GetComponent<ObstacleItemNetDataComponent, Game>();
		m_ObstacleItemInfoComponent = AttachedEntity.GetComponent<ObstacleItemInfoComponent, Game>();
		ObstacleItem obstacleItemConfig = ObstacleItemInfoComponent.obstacleItemConfig;
		InitializeProperty(component.ObstacleItemId);
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsRunningDedicatedServer())
		{
			OnInitialize_Server(component, obstacleItemConfig);
		}
		if (AttachedWorld.IsRunningClient())
		{
			OnInitialize_Client(component, obstacleItemConfig);
		}
	}

	private void OnInitialize_Server(ObstacleItemNetDataComponent ObstacleItemNetDataComp, ObstacleItem config)
	{
		ObstacleItemDataInfo obstacleItemDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID);
		obstacleItemDataInfoWithEntity.Position += new float3(config.SpawnOffset.GetByIndex(0), config.SpawnOffset.GetByIndex(1), config.SpawnOffset.GetByIndex(2)) * 0.001f;
		if (config.BIsNotVertical == 0)
		{
			float3 forward = math.mul(obstacleItemDataInfoWithEntity.Rotation, float3.forward);
			forward.y = 0f;
			quaternion rotation = quaternion.LookRotationSafe(forward, float3.up);
			obstacleItemDataInfoWithEntity.Rotation = rotation;
		}
		if (config.FollowType == 1)
		{
			ObstacleItemNetDataComp.FollowEntityId = ObstacleItemNetDataComp.CasterEntityId;
			obstacleItemDataInfoWithEntity.FollowTarget = ObstacleItemNetDataComp.FollowEntityId;
			obstacleItemDataInfoWithEntity.FollowOffset = new float3(config.SpawnOffset.GetByIndex(0), config.SpawnOffset.GetByIndex(1), config.SpawnOffset.GetByIndex(2)) * 0.001f;
		}
		else if (config.FollowType == 2)
		{
			ObstacleItemNetDataComp.FollowEntityId = ObstacleItemNetDataComp.OwnerEntityId;
			obstacleItemDataInfoWithEntity.FollowTarget = ObstacleItemNetDataComp.FollowEntityId;
			obstacleItemDataInfoWithEntity.FollowOffset = new float3(config.SpawnOffset.GetByIndex(0), config.SpawnOffset.GetByIndex(1), config.SpawnOffset.GetByIndex(2)) * 0.001f;
		}
		if (config.BIsNeedCreateOnGround == 1)
		{
			float3 position = obstacleItemDataInfoWithEntity.Position;
			position.y += 0.05f;
			float3 endTrace = position + float3.down * 50f;
			ImpactInfo impactInfo = new ImpactInfo();
			if (AttachedWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(AttachedWorld, position, endTrace, PhysicsLayerDefine.GetAoeGroundCheckFlag(), ref impactInfo))
			{
				obstacleItemDataInfoWithEntity.Position = impactInfo.HitLocation + impactInfo.HitNormal * 0.08f;
				obstacleItemDataInfoWithEntity.Position.y += (float)config.SpawnOffset.GetByIndex(1) * 0.001f;
			}
		}
		ObstacleItemNetDataComp.Position = obstacleItemDataInfoWithEntity.Position;
		ObstacleItemNetDataComp.Rotation = obstacleItemDataInfoWithEntity.Rotation;
		ObstacleItemNetDataComp.FollowEntityId = obstacleItemDataInfoWithEntity.FollowTarget;
		BindObstacleItemToOwner();
	}

	private void OnInitialize_Client(ObstacleItemNetDataComponent ObstacleItemNetDataComp, ObstacleItem config)
	{
		ObstacleItemTransformLerpComponent component = AttachedEntity.GetComponent<ObstacleItemTransformLerpComponent, Game>();
		component.FinishInit = true;
		component.CurrentLogicPosition = ObstacleItemNetDataComp.Position;
		component.LastLogicPosition = ObstacleItemNetDataComp.Position;
		component.CurrentPosition = ObstacleItemNetDataComp.Position;
		component.CurrentRotation = ObstacleItemNetDataComp.Rotation;
		component.ElapsedTime = 0f;
		if (ObstacleItemNetDataComp.FollowEntityId != 0)
		{
			component.FollowEntityId = ObstacleItemNetDataComp.FollowEntityId;
			component.FollowOffset = new float3(config.SpawnOffset.GetByIndex(0), config.SpawnOffset.GetByIndex(1), config.SpawnOffset.GetByIndex(2)) * 0.001f;
		}
	}

	public void DestroyObstacleItemImmediately()
	{
		ObstacleItemDataInfo obstacleItemDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID);
		if (obstacleItemDataInfoWithEntity != null)
		{
			obstacleItemDataInfoWithEntity.bIsNeedForceRemove = true;
		}
	}

	public override void OnExecute()
	{
	}

	public override void OnShutDown()
	{
		AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().RemoveObstacleItemDataInfoWithEntity(AttachedEntity.ID);
		DestroyObstacleItemImmediately();
		m_ObstacleItemInfoComponent = null;
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			UnBindObstacleItemToOwner();
		}
		base.OnShutDown();
	}

	private void InitializeProperty(int ObstacleItemId)
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			ObstacleItem obstacleItemConfig = ObstacleItemInfoComponent.obstacleItemConfig;
			PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent>();
			float num = obstacleItemConfig.Health;
			ObstacleItemDataInfo obstacleItemDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID);
			if (obstacleItemDataInfoWithEntity != null)
			{
				num = obstacleItemDataInfoWithEntity.RankFactor.Modify(num);
			}
			component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, num, bIsNeedRep: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.Health, num, bIsNeedRep: true);
		}
	}

	public override float3 GetLogicPos()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			return AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID)?.Position ?? float3.zero;
		}
		return AttachedEntity.GetComponent<ObstacleItemTransformLerpComponent, Game>().CurrentLogicPosition;
	}

	public override quaternion GetLogicRotation()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			return AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID)?.Rotation ?? quaternion.identity;
		}
		return AttachedEntity.GetComponent<ObstacleItemTransformLerpComponent, Game>().CurrentRotation;
	}

	public override float3 GetLogicForwardVector()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			ObstacleItemDataInfo obstacleItemDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(AttachedEntity.ID);
			if (obstacleItemDataInfoWithEntity == null)
			{
				return float3.zero;
			}
			return math.mul(obstacleItemDataInfoWithEntity.Rotation, float3.forward);
		}
		return math.mul(AttachedEntity.GetComponent<ObstacleItemTransformLerpComponent, Game>().CurrentRotation, float3.forward);
	}

	private void BindObstacleItemToOwner()
	{
		ObstacleItemNetDataComponent component = AttachedEntity.GetComponent<ObstacleItemNetDataComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(component.OwnerEntityId);
		if (entity == null)
		{
			return;
		}
		RoleDerivativeBindComponent component2 = entity.GetComponent<RoleDerivativeBindComponent>();
		if (component2 != null && !component2.ObstacleEntityIdList.Contains(AttachedEntity.ID))
		{
			component2.ObstacleEntityIdList.Add(AttachedEntity.ID);
			if (!component2.SpawnedObstacleItemDict.TryGetValue(component.ObstacleItemId, out List<uint> value))
			{
				value = CollectionPool<List<uint>, uint>.Get();
				component2.SpawnedObstacleItemDict.Add(component.ObstacleItemId, value);
			}
			value.Add(AttachedEntity.ID);
			entity.ModifyComponent<RoleDerivativeBindComponent, Game>(1);
		}
	}

	private void UnBindObstacleItemToOwner()
	{
		ObstacleItemNetDataComponent component = AttachedEntity.GetComponent<ObstacleItemNetDataComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(component.OwnerEntityId);
		if (entity == null)
		{
			return;
		}
		RoleDerivativeBindComponent component2 = entity.GetComponent<RoleDerivativeBindComponent>();
		if (component2 == null)
		{
			return;
		}
		int num = component2.ObstacleEntityIdList.IndexOf(AttachedEntity.ID);
		if (num >= 0)
		{
			component2.ObstacleEntityIdList.RemoveAt(num);
		}
		if (component2.SpawnedObstacleItemDict.TryGetValue(component.ObstacleItemId, out List<uint> value))
		{
			value.Remove(AttachedEntity.ID);
			if (value.Count == 0)
			{
				CollectionPool<List<uint>, uint>.Release(value);
				component2.SpawnedObstacleItemDict.Remove(component.ObstacleItemId);
			}
		}
		entity.ModifyComponent<RoleDerivativeBindComponent, Game>(1);
	}

	public override void CalcFinalDamage(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		if (damageInfo.DamageTags != null && damageInfo.DamageTags.Count > 0)
		{
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.Initialize(damageInfo.DamageTags.Count);
			obj.AddTagListToContainer(world, damageInfo.DamageTags);
			damageInfo.DamageNum.TotalDamageNum = GamePlayStaticUtils.GetModifyDamageNumByTag(world, damageInfo.CasterEntityID, obj, damageInfo.DamageNum.TotalDamageNum);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		CalFinalDamage(world, damageInfo, ref damageSettlementContext);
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
	}

	private static FDamageNum CalFinalDamage(World world, ApplyDamageInfo damageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		float num = damageInfo.DamageNum.NormalDamageNum;
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, damageInfo.DamageTags);
		List<BDRaisePropertyValue> list = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		List<BDRaisePropertyValue> list2 = CollectionPool<List<BDRaisePropertyValue>, BDRaisePropertyValue>.Get();
		float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.CauseDamageRate, obj, list);
		float finalPropertyValue2 = PropertyUtils.GetFinalPropertyValue(world, damageInfo.CasterEntityID, EPropertyEnum.MultiplyCauseDamageRate, obj, list2);
		GamePlayStaticUtils.CalculateBDRaise(num, list, damageInfo);
		num *= 1f + finalPropertyValue;
		damageSettlementContext.casterDamageRate = 1f + finalPropertyValue;
		GamePlayStaticUtils.CalculateBDRaise(num, list2, damageInfo);
		num *= finalPropertyValue2;
		damageSettlementContext.multiplyCauseDamageRate = finalPropertyValue2;
		damageInfo.DamageNum.WeaponDamageRate = 1f;
		damageInfo.DamageNum.DamageCorrectCoe = (1f + finalPropertyValue) * finalPropertyValue2;
		damageInfo.DamageNum.NormalDamageNum = num;
		damageInfo.DamageNum.PenetrateArmorDamageNum = 0f;
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list);
		GamePlayStaticUtils.ReleaseBDRaisePropertyValue(list2);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		return damageInfo.DamageNum;
	}

	public override bool IsAttackableToAoe()
	{
		if (!AttachedEntity.HasTag(36))
		{
			return false;
		}
		return ObstacleItemInfoComponent.obstacleItemConfig.IgnoreAoe == 0;
	}

	public override bool IsBlockAoeCheck()
	{
		if (!AttachedEntity.HasTag(36))
		{
			return false;
		}
		return ObstacleItemInfoComponent.obstacleItemConfig.IgnoreAoe == 0;
	}

	public uint GetTeamGroupID()
	{
		return (AttachedEntity?.GetComponent<ObstacleItemNetDataComponent, Game>())?.TeamId ?? 0;
	}

	public ECamp GetCampEnum()
	{
		return (ECamp)((AttachedEntity?.GetComponent<ObstacleItemNetDataComponent, Game>())?.Camp ?? 0);
	}

	public void SetCampEnum(ECamp value)
	{
	}
}
