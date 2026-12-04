using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

public static class MoveUtil
{
	public enum EAdditiveMovementType : byte
	{
		None,
		Ability,
		DriftPlatform
	}

	public struct AdditiveMovementInfo
	{
		public uint MoveEntityId;

		public uint CasterEntityId;

		public float3 AdditiveMovementVelocity;

		public EAdditiveMovementType MovementType;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct MoveConfigParam
	{
	}

	private const int PhysicsIgnoreConfigId = 35101;

	private static GameStaticsDetailComponent _gameStaticsDetailComponent;

	public const string AssetMoveConfigSOPath = "Configs/ExportConfig/MoveConfig/AbilityMoveConfigs/";

	private static bool CheckEntityIsStop(Entity entity)
	{
		if (entity == null)
		{
			return false;
		}
		VelocityComponent component = entity.GetComponent<VelocityComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return math.length(component.DesiredVelocity) <= 0.01f;
	}

	public static ECollisionType GetCollisionType(Entity entity, Transform colliderTransform)
	{
		if (entity == null || colliderTransform == null)
		{
			return ECollisionType.NotFind;
		}
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null)
		{
			return ECollisionType.NotFind;
		}
		int hashCode = colliderTransform.GetHashCode();
		return component.collisionDict.GetValueOrDefault(hashCode, ECollisionType.NotFind);
	}

	private static void ClearCollisionInfo(Entity entity, int hashCode, MovementFSMComponent movementFsmComp = null)
	{
		if (entity == null || hashCode == 0)
		{
			return;
		}
		if (movementFsmComp == null)
		{
			movementFsmComp = entity.GetComponent<MovementFSMComponent, Game>();
			if (movementFsmComp == null)
			{
				return;
			}
		}
		movementFsmComp.collisionDict[hashCode] = ECollisionType.None;
	}

	private static void CacheCollisionInfo(Entity entity, int hashCode, MovementFSMComponent movementFsmComp = null, ECollisionType collisionType = ECollisionType.CanBePushed)
	{
		if (entity == null || hashCode == 0 || collisionType == ECollisionType.None)
		{
			return;
		}
		if (movementFsmComp == null)
		{
			movementFsmComp = entity.GetComponent<MovementFSMComponent, Game>();
			if (movementFsmComp == null)
			{
				return;
			}
		}
		movementFsmComp.collisionDict[hashCode] = collisionType;
	}

	private static bool EntityIsMovable(Entity entity)
	{
		if (PawnUtil.IsTurret(entity) || PawnUtil.IsCar(entity))
		{
			return false;
		}
		return true;
	}

	public static bool CheckIsColliderValidForCollisions(World world, Entity selfEntity, Collider selfCollider, Collider targetCollider, Entity targetEntity = null)
	{
		if (targetCollider == null || selfCollider == null || targetCollider == selfCollider || selfEntity == null)
		{
			return false;
		}
		int entityIgnoreLayer = GetEntityIgnoreLayer(world, selfEntity);
		int hashCode = targetCollider.transform.GetHashCode();
		MovementFSMComponent component = selfEntity.GetComponent<MovementFSMComponent, Game>();
		if (component != null)
		{
			ClearCollisionInfo(selfEntity, hashCode, component);
		}
		if (targetEntity != null)
		{
			if (targetEntity.ID == selfEntity.ID)
			{
				return false;
			}
			if (!EntityIsMovable(selfEntity))
			{
				CacheCollisionInfo(selfEntity, hashCode, component, ECollisionType.CanPush);
				return true;
			}
			if (!EntityIsMovable(targetEntity))
			{
				CacheCollisionInfo(selfEntity, hashCode, component);
				return true;
			}
			bool flag = PawnUtil.IsMinion(targetEntity);
			bool flag2 = PawnUtil.IsMinion(selfEntity);
			if (flag2 & flag)
			{
				CacheCollisionInfo(selfEntity, hashCode, component);
				return true;
			}
			if (flag2 | flag)
			{
				return false;
			}
			if (PawnUtil.IsRole(targetEntity) && PawnUtil.IsDead(targetEntity))
			{
				return false;
			}
			if (TeamUtils.IsTeamMate(selfEntity, targetEntity))
			{
				if (!CheckEntityIsStop(selfEntity))
				{
					return false;
				}
				if (PawnUtil.IsSoldier(targetEntity))
				{
					CacheCollisionInfo(selfEntity, hashCode, component, ECollisionType.CanPush);
					return true;
				}
				if (!CheckEntityIsStop(targetEntity))
				{
					return false;
				}
				CacheCollisionInfo(selfEntity, hashCode, component);
				return true;
			}
			CacheCollisionInfo(selfEntity, hashCode, component);
			return true;
		}
		if (entityIgnoreLayer > 0 && IsLayerInMask(targetCollider.gameObject.layer, entityIgnoreLayer))
		{
			return false;
		}
		bool flag3 = false;
		flag3 = ((!IsAirWall(targetCollider)) ? (!Physics.GetIgnoreCollision(selfCollider, targetCollider)) : CheckAirWall(world, selfEntity, selfCollider, targetCollider));
		if (flag3)
		{
			CacheCollisionInfo(selfEntity, hashCode, component);
		}
		return flag3;
	}

	private static bool CheckAirWall(World world, Entity selfEntity, Collider selfCollider, Collider targetCollider)
	{
		return targetCollider.gameObject.GetComponent<IAirBox>()?.CheckBlockMovement(selfEntity) ?? false;
	}

	private static bool IsAirWall(Collider targetCollider)
	{
		if (targetCollider.gameObject.layer != LayerMask.NameToLayer("GamePlay/Layer_AirBox"))
		{
			return targetCollider.gameObject.GetComponent<IAirBox>() != null;
		}
		return true;
	}

	public static int GetEntityIgnoreLayer(World world, Entity entity)
	{
		if (!GamePlayStaticUtils.IsInStatusEffect(world, entity.ID, EStatusEffectType.PhysicIgnore))
		{
			return 0;
		}
		List<int> list = (world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbGameConst.Get(35101))?.IntArray;
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in list)
		{
			num |= 1 << item;
		}
		return num;
	}

	private static bool IsLayerInMask(int layer, int layerMask)
	{
		return ((1 << layer) & layerMask) != 0;
	}

	public static void SetAdditiveMovement(World world, AdditiveMovementInfo additiveMovementInfo)
	{
	}

	public static void ShouldForceUnGroundByAdditiveMove(World world, Entity moveEntity)
	{
		AdditiveMovementComponent component = moveEntity.GetComponent<AdditiveMovementComponent, Game>();
		if (component != null && !(component.AdditiveVelocity.y <= 0f))
		{
			VelocityComponent component2 = moveEntity.GetComponent<VelocityComponent, Game>();
			if (component2 != null && component2.IsGrounded && (component2.DesiredVelocity + component.AdditiveVelocity).y > 0f && world.GetEntityActor<IEntityActor>(moveEntity) is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy)
			{
				kinematicCharacterControllerProxy.ForceUnGround();
			}
		}
	}

	public static bool RemoveCarryingEntity(World world, uint carryEntityID, DriftCarrierComponent carrierComponent, uint leaveEntityId)
	{
		if (!carrierComponent.CheckCarryingEntity(leaveEntityId))
		{
			return false;
		}
		Entity entity = world.GetEntity(carryEntityID);
		if (entity == null)
		{
			return false;
		}
		Entity entity2 = world.GetEntity(leaveEntityId);
		if (entity2 == null)
		{
			return carrierComponent.RemoveEntityById(carryEntityID, leaveEntityId);
		}
		if (!carrierComponent.RemoveNormalCarryingEntity(entity, entity2))
		{
			return false;
		}
		entity.ModifyComponent<DriftCarrierComponent, Game>(1);
		CarriedByComponent component = entity2.GetComponent<CarriedByComponent, Game>();
		if (component != null)
		{
			component.CarrierEntityID = 0u;
			entity2.ModifyComponent<CarriedByComponent, Game>(1);
			entity2.RemoveTag(22);
		}
		return true;
	}

	public static bool TryAddCarryingEntity(World world, Entity carrierEntity, Entity carriedEntity)
	{
		float3 logicPosition = carriedEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		return TryAddCarryingEntity(world, carrierEntity, carriedEntity, logicPosition);
	}

	public static bool TryAddCarryingEntity(World world, Entity carrierEntity, Entity carriedEntity, float3 hitPoint)
	{
		DriftCarrierComponent component = carrierEntity.GetComponent<DriftCarrierComponent, Game>();
		if (component == null)
		{
			return false;
		}
		float3 logicPosition = carriedEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 logicRotation = carriedEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
		float3 logicPosition2 = carrierEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 logicRotation2 = carrierEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
		quaternion q = quaternion.Euler(math.radians(logicRotation2));
		quaternion quaternion2 = math.mul(b: quaternion.Euler(math.radians(logicRotation)), a: math.inverse(q));
		float3 float5 = math.rotate(math.inverse(q), logicPosition - logicPosition2);
		if (world.IsRunningClient())
		{
			component.UpdateNormalCarryingEntity(carriedEntity.ID, float5, quaternion2);
			return true;
		}
		bool isKccType = carriedEntity.HasTag(21);
		if (!component.AddNormalCarryingEntity(carriedEntity, carriedEntity, float5, quaternion2))
		{
			return false;
		}
		carrierEntity.ModifyComponent<DriftCarrierComponent, Game>(1);
		CarriedByComponent carriedByComponent = carriedEntity.GetComponent<CarriedByComponent, Game>();
		if (carriedByComponent == null)
		{
			carriedByComponent = carriedEntity.AddComponent<CarriedByComponent>(1);
		}
		carriedByComponent.isKccType = isKccType;
		carriedByComponent.EnterFrame = world.CommandFrame;
		carriedByComponent.IsIgnoreAComparePosition = true;
		carriedByComponent.CarrierEntityID = carrierEntity.ID;
		carriedByComponent.CarriedEnterPos = logicPosition;
		carriedByComponent.CarriedEnterRot = logicRotation;
		carriedByComponent.CarrieyEnterPos = logicPosition2;
		carriedByComponent.CarrieyEnterRot = logicRotation2;
		carriedByComponent.CarriedRelativeRot = quaternion2.ToEular();
		carriedByComponent.CarriedRelativePosition = float5;
		carriedEntity.ModifyComponent<CarriedByComponent, Game>(1);
		carriedEntity.AddTag(22);
		return true;
	}

	public static bool GetIsGrounded(World world, Entity entity, bool isAutonomous)
	{
		bool result = true;
		VelocityComponent component = entity.GetComponent<VelocityComponent, Game>();
		if (component != null)
		{
			result = component.IsGrounded;
		}
		return result;
	}

	public static float3 GetEntityPosition(World world, Entity entity, bool isRenderFrame)
	{
		float3 result = float3.zero;
		if (!isRenderFrame)
		{
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				result = component.LogicPosition;
			}
		}
		else if (entity.GetEntityActor<IEntityActor>() is ITransformView transformView)
		{
			result = transformView.GetAvatarPosition();
		}
		return result;
	}

	public static float3 GetEntityRotation(World world, Entity entity, bool isRenderFrame)
	{
		float3 result = float3.zero;
		if (!isRenderFrame)
		{
			TransformRotationComponent component = entity.GetComponent<TransformRotationComponent, Game>();
			if (component != null)
			{
				result = component.LogicRotation;
			}
		}
		else if (entity.GetEntityActor<IEntityActor>() is ITransformView transformView)
		{
			result = transformView.GetRotationEuler();
		}
		return result;
	}

	public static void TryMoveCarriedEntity(World world, Entity carrierEntity, bool isRenderFrame = false)
	{
		DriftCarrierComponent component = carrierEntity.GetComponent<DriftCarrierComponent, Game>();
		if (component == null || component.CarryingNormalEntityList.Count == 0)
		{
			return;
		}
		float3 entityPosition = GetEntityPosition(world, carrierEntity, isRenderFrame);
		quaternion parentRotation = quaternion.Euler(math.radians(GetEntityRotation(world, carrierEntity, isRenderFrame)));
		bool flag = world.IsStandalone || world.IsRunningDedicatedServer();
		for (int i = 0; i < Enumerable.Count(component.CarryingNormalEntityList); i++)
		{
			uint id = component.CarryingNormalEntityList.get_Item(i);
			Entity entity = world.GetEntity(id);
			if (entity == null || (flag && entity.HasTag(21)))
			{
				continue;
			}
			bool flag2 = entity.IsAutonomousEntity(world);
			if (((!flag && !isRenderFrame) & flag2) || !GetIsGrounded(world, entity, flag2))
			{
				continue;
			}
			ITransformView transformView = entity.GetEntityActor<IEntityActor>() as ITransformView;
			float3 carriedRotationEuler = math.radians(GetEntityRotation(world, entity, isRenderFrame));
			float3 float5 = CalculateChildPosition(entityPosition, parentRotation, component.CarryEntityLocalPositionList.get_Item(i));
			quaternion q = CalculateChildRotation(parentRotation, quaternion.Euler(component.CarryEntityLocalRotationList.get_Item(i)));
			float3 childRotationEuler = GetChildRotationEuler(carriedRotationEuler, q.ToEular());
			if (transformView != null)
			{
				if (flag || !flag2)
				{
					transformView.SetPosition(float5);
				}
				else if (isRenderFrame)
				{
					transformView.SetAvatarPosition(float5);
				}
				if (flag || !flag2)
				{
					transformView.SetRotation(quaternion.Euler(childRotationEuler));
				}
				else if (isRenderFrame)
				{
					transformView.SetAvatarRotation(quaternion.Euler(childRotationEuler));
				}
			}
		}
	}

	public static void TryMoveVehicleCarriedEntity(World world, Entity vehicleEntity, Entity carriedEntity, float3 posOffset)
	{
		if (vehicleEntity != null && carriedEntity != null)
		{
			TransformPositionComponent component = vehicleEntity.GetComponent<TransformPositionComponent, Game>();
			TransformRotationComponent component2 = vehicleEntity.GetComponent<TransformRotationComponent, Game>();
			float3 logicPosition = component.LogicPosition;
			quaternion parentRotation = quaternion.Euler(math.radians(component2.LogicRotation));
			TransformPositionComponent component3 = carriedEntity.GetComponent<TransformPositionComponent, Game>();
			TransformRotationComponent component4 = carriedEntity.GetComponent<TransformRotationComponent, Game>();
			float3 float5 = math.radians(component4.LogicRotation);
			float3 x = CalculateChildPosition(logicPosition, parentRotation, component3.LogicPosition);
			quaternion q = CalculateChildRotation(parentRotation, quaternion.Euler(component4.LogicRotation));
			float3 childRotationEuler = GetChildRotationEuler(float5, q.ToEular());
			if (carriedEntity.GetEntityActor<IEntityActor>() is ITransformView transformView)
			{
				transformView.SetPosition(logicPosition + posOffset);
				math.distance(x, component3.LogicPosition);
				_ = 0.05f;
				math.distance(childRotationEuler, float5);
				_ = 0.05f;
			}
		}
	}

	public static float3 CalculateChildPosition(float3 parentPosition, quaternion parentRotation, float3 initialLocalPosition)
	{
		float3 float5 = math.rotate(parentRotation, initialLocalPosition);
		return parentPosition + float5;
	}

	private static float3 GetChildRotationEuler(float3 carriedRotationEuler, float3 newChildRotEuler, bool onlyRotateY = true)
	{
		if (onlyRotateY)
		{
			return new float3(carriedRotationEuler.x, newChildRotEuler.y, carriedRotationEuler.z);
		}
		return newChildRotEuler;
	}

	public static quaternion CalculateChildRotation(quaternion parentRotation, quaternion initialLocalRotation)
	{
		return math.mul(parentRotation, initialLocalRotation);
	}

	public static void SetIsGroundTrue(Entity player)
	{
		VelocityComponent component = player.GetComponent<VelocityComponent, Game>();
		if (component != null)
		{
			component.IsGrounded = true;
		}
	}

	public static void RolePawnUpdateMovementInfo(World world, Entity player, float deltaTime, bool isPassInterval)
	{
		if (_gameStaticsDetailComponent == null)
		{
			_gameStaticsDetailComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		}
		if (!(player.GetEntityActor<IEntityActor>() is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy))
		{
			return;
		}
		TransformPositionComponent component = player.GetComponent<TransformPositionComponent, Game>();
		VelocityComponent component2 = player.GetComponent<VelocityComponent, Game>();
		AccelerationComponent component3 = player.GetComponent<AccelerationComponent, Game>();
		component2.IsGrounded = kinematicCharacterControllerProxy.GetIsGrounded();
		component2.LastFrameVelocity = component2.ActualVelocity;
		component2.ActualVelocity = kinematicCharacterControllerProxy.GetActualVelocity();
		component3.ActualAcceleration = ((deltaTime == 0f) ? ((float3)0) : ((component2.ActualVelocity - component2.LastFrameVelocity) / deltaTime));
		float3 logicPosition = component.LogicPosition;
		component.LogicPosition = (kinematicCharacterControllerProxy as ITransformView).GetPosition();
		if (world.IsRunningDedicatedServer())
		{
			float num = math.distance(logicPosition, component.LogicPosition);
			if (num > 0.1f)
			{
				_gameStaticsDetailComponent.TryGetRoleStatisDetail(player.ID).RoleTotalDistanceMoved += num;
			}
		}
	}

	public static void UpdateActualAdditiveMovementInfo(World world, Entity entity)
	{
		if (entity.GetEntityActor<IEntityActor>() is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy)
		{
			AdditiveMovementComponent component = entity.GetComponent<AdditiveMovementComponent, Game>();
			if (component != null)
			{
				component.LastFrameActualAdditiveVelocity = component.ActualAdditiveVelocity;
				component.ActualAdditiveVelocity = kinematicCharacterControllerProxy.GetActualAdditiveVelocity();
			}
		}
	}

	public static void MonsterUpdateMovementInfo(World world, Entity entity, float deltaTime, bool isPassInterval)
	{
		VelocityComponent component = entity.GetComponent<VelocityComponent>();
		INavigationAgent navigationAgent = entity.GetEntityActor<IEntityActor>() as INavigationAgent;
		component.ActualVelocity = navigationAgent.GetVelocity();
		component.IsGrounded = navigationAgent.IsOnGround();
		if (component.UnTickable)
		{
			return;
		}
		float3 position = (world.GetEntityActor<IEntityActor>(entity) as ITransformView).GetPosition();
		entity.GetComponent<TransformPositionComponent>().LogicPosition = position;
		AccelerationComponent component2 = entity.GetComponent<AccelerationComponent, Game>();
		component2.DesiredAcceleration = navigationAgent.GetAcceleration();
		if (isPassInterval)
		{
			float num = deltaTime / world.ConstantCommandFrameInterval;
			component.ActualVelocity *= num;
			component2.DesiredAcceleration *= num;
			if (component.ActualVelocity.y < 0f)
			{
				component.ActualVelocity.y = 0f;
			}
		}
	}

	public static float3 GetAdditiveVelocity(Entity entity)
	{
		return (entity?.GetComponent<AdditiveMovementComponent, Game>())?.AdditiveVelocity ?? float3.zero;
	}

	public static float GetPawnJumpSpeedRate(World world, uint entityID)
	{
		return 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entityID, EPropertyEnum.JumpSpeedRate);
	}

	public static float GetPawnProceduralMoveSpeedMagnification(World world, uint entityID)
	{
		return 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entityID, EPropertyEnum.DisplacementDistanceRate);
	}

	public static float GetPawnSpeedRate(World world, uint entityID)
	{
		return 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entityID, EPropertyEnum.MoveSpeedRate);
	}

	public static float GetPawnSpeed(World world, uint entityID, float originValue)
	{
		return GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.moveSpeed, originValue, entityID);
	}

	public static float GetPawnSpeedRate(World world, Entity entity)
	{
		return 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MoveSpeedRate);
	}

	public static void GetPawnVelocityWithSpeedRate(World world, Entity entity, ref float3 currentVelocity)
	{
		float num = 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MoveSpeedRate);
		currentVelocity.x *= num;
		currentVelocity.z *= num;
	}

	public static quaternion GetQuaternion(float3 rotation)
	{
		return quaternion.Euler(math.radians(rotation));
	}

	public static float3 ProjectOnPlane(float3 v, float3 normal)
	{
		return v - math.dot(v, normal) * normal;
	}

	public static MovementConfigBase GetMoveConfigById(World world, int configId)
	{
		Dictionary<int, MovementConfigBase> id2MoveConfigData = GameConfigManager.GetId2MoveConfigData(world);
		if (id2MoveConfigData.TryGetValue(configId, out var value))
		{
			return value;
		}
		MoveConfigs moveConfigs = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMoveConfigs.Get(configId);
		if (moveConfigs == null)
		{
			return null;
		}
		string path = "";
		if (world.IsRunningClient())
		{
			path = moveConfigs.ClientConfigName;
		}
		else if (world.IsRunningDedicatedServer())
		{
			path = moveConfigs.ServerConfigPath;
		}
		MovementConfigBase movementConfigBase = world.GetService<IUnityAsioService>(EServiceType.AsioService).LoadScriptObjectAsset<MovementConfigBase>(path);
		if (movementConfigBase == null)
		{
			return null;
		}
		id2MoveConfigData.TryAdd(configId, movementConfigBase);
		return movementConfigBase;
	}

	public static MovementConfigBase GetMoveConfigByName(World world, string movementConfigFilename)
	{
		Dictionary<string, MovementConfigBase> nameToMoveConfigData = GameConfigManager.GetNameToMoveConfigData(world);
		if (nameToMoveConfigData.TryGetValue(movementConfigFilename, out var value))
		{
			return value;
		}
		string path = "";
		if (world.IsRunningClient())
		{
			path = movementConfigFilename;
		}
		else if (world.IsRunningDedicatedServer())
		{
			path = "Configs/ExportConfig/MoveConfig/AbilityMoveConfigs/" + movementConfigFilename;
		}
		MovementConfigBase movementConfigBase = world.GetService<IUnityAsioService>(EServiceType.AsioService).LoadScriptObjectAsset<MovementConfigBase>(path);
		_ = movementConfigBase == null;
		nameToMoveConfigData.Add(movementConfigFilename, movementConfigBase);
		return movementConfigBase;
	}

	private static void ServerChangeClientMoveState(World world, Entity entity, BaseMoveStateInfo baseMoveStateInfo, CustomMovementConfigData customMovementConfigData)
	{
		if (baseMoveStateInfo.MoveConfigId == 0 || entity == null || !PawnUtil.IsRole(entity))
		{
			return;
		}
		Entity playerEntityByRoleEntity = PawnUtil.GetPlayerEntityByRoleEntity(world, entity);
		if (playerEntityByRoleEntity == null)
		{
			return;
		}
		PlayerIdComponent component = playerEntityByRoleEntity.GetComponent<PlayerIdComponent, Game>();
		if (component == null)
		{
			return;
		}
		uint playerId = component.PlayerId;
		if (!customMovementConfigData.isAdditiveMove)
		{
			switch ((EMoveState)customMovementConfigData.eMoveState)
			{
			case EMoveState.CustomVelocity:
				TryTriggerCustomVelocityMove(world, playerId, customMovementConfigData, baseMoveStateInfo);
				return;
			case EMoveState.DashMove:
			case EMoveState.MonsterProceduralMove:
			case EMoveState.CommonProceduralMove:
				TryTriggerDisplacementCurveMove(world, playerId, customMovementConfigData, baseMoveStateInfo);
				return;
			}
			if (ReliableMsgManager.Alloc(ReliableEventIndex<ChangeMoveStateReliableMsg>.Index) is ChangeMoveStateReliableMsg changeMoveStateReliableMsg)
			{
				changeMoveStateReliableMsg.MoveStateInfo = baseMoveStateInfo;
				ReliableEventUtil.ServerSendReliableEventToPlayer(world, changeMoveStateReliableMsg, playerId);
			}
			return;
		}
		switch ((EAdditiveMoveState)customMovementConfigData.eMoveState)
		{
		case EAdditiveMoveState.CustomVelocity:
			TryTriggerCustomVelocityMove(world, playerId, customMovementConfigData, baseMoveStateInfo);
			return;
		case EAdditiveMoveState.ProceduralMove:
			TryTriggerDisplacementCurveMove(world, playerId, customMovementConfigData, baseMoveStateInfo);
			return;
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ChangeMoveStateReliableMsg>.Index) is ChangeMoveStateReliableMsg changeMoveStateReliableMsg2)
		{
			changeMoveStateReliableMsg2.MoveStateInfo = baseMoveStateInfo;
			ReliableEventUtil.ServerSendReliableEventToPlayer(world, changeMoveStateReliableMsg2, playerId);
		}
	}

	public static void ProcessPassiveGroup(World world, Entity entity, int _passiveGroupId, bool _inEnter)
	{
		if ((!world.IsRunningClient() || world.IsStandalone) && _passiveGroupId > 0)
		{
			if (_inEnter)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = entity.ID;
				passiveGroupFromParams.TargetEntityID = entity.ID;
				passiveGroupFromParams.PassiveGroupID = _passiveGroupId;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(world, pParams, null, isServerPawnSetup: true);
			}
			else
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(world, entity.ID, entity.ID, _passiveGroupId);
			}
		}
	}

	private static void TryTriggerCustomVelocityMove(World world, uint playerId, CustomMovementConfigData customMovementConfigData, BaseMoveStateInfo baseMoveStateInfo)
	{
		if (customMovementConfigData is CustomOverrideVelocityMovementConfig customOverrideVelocityMovementConfig && ReliableMsgManager.Alloc(ReliableEventIndex<ChangeMoveStateCustomVelocityReliableMsg>.Index) is ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg)
		{
			changeMoveStateCustomVelocityReliableMsg.MoveStateInfo = baseMoveStateInfo;
			changeMoveStateCustomVelocityReliableMsg.CustomConfig = customOverrideVelocityMovementConfig.customVelocity;
			ReliableEventUtil.ServerSendReliableEventToPlayer(world, changeMoveStateCustomVelocityReliableMsg, playerId);
		}
	}

	private static void TryTriggerDisplacementCurveMove(World world, uint playerId, CustomMovementConfigData customMovementConfigData, BaseMoveStateInfo baseMoveStateInfo)
	{
		if (customMovementConfigData is CustomDisplacementCurveConfig customDisplacementCurveConfig && ReliableMsgManager.Alloc(ReliableEventIndex<ChangeDisplacementCurveMoveReliableMsg>.Index) is ChangeDisplacementCurveMoveReliableMsg changeDisplacementCurveMoveReliableMsg)
		{
			changeDisplacementCurveMoveReliableMsg.MoveStateInfo = baseMoveStateInfo;
			changeDisplacementCurveMoveReliableMsg.CustomConfig = customDisplacementCurveConfig.config;
			ReliableEventUtil.ServerSendReliableEventToPlayer(world, changeDisplacementCurveMoveReliableMsg, playerId);
		}
	}

	public static void TryChangeServerMoveState_Base(World world, Entity entity, BaseMoveStateInfo info)
	{
		if (entity != null && ReliableMsgManager.Alloc(ReliableEventIndex<ChangeMoveStateReliableMsg>.Index) is ChangeMoveStateReliableMsg changeMoveStateReliableMsg)
		{
			changeMoveStateReliableMsg.MoveStateInfo = info;
			ReliableEventUtil.ClientSendReliableEvent(world, changeMoveStateReliableMsg);
		}
	}

	public static void TryChangeServerMoveState_Vault(World world, Entity entity, VaultMoveTargetInfo info)
	{
		if (entity != null && ReliableMsgManager.Alloc(ReliableEventIndex<ChangeMoveStateVaultReliableMsg>.Index) is ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg)
		{
			changeMoveStateVaultReliableMsg.TargetEntityId = entity.ID;
			changeMoveStateVaultReliableMsg.Info = info;
			ReliableEventUtil.ClientSendReliableEvent(world, changeMoveStateVaultReliableMsg);
		}
	}

	public static void SetOverrideGravity(World world, Entity entity, bool enabled, float3 overrideGravity)
	{
		VelocityComponent component = entity.GetComponent<VelocityComponent, Game>();
		if (component != null)
		{
			component.UseOverrideGravity = enabled;
			component.OverrideGravity = overrideGravity;
		}
	}

	public static void InitMovementFSMComponent(World world, Entity entity)
	{
		MovementFSMComponent movementFSMComponent = entity.GetComponent<MovementFSMComponent, Game>();
		if (movementFSMComponent == null)
		{
			movementFSMComponent = entity.AddComponent<MovementFSMComponent, Game>(1);
		}
		if (movementFSMComponent.CustomFSM == null)
		{
			movementFSMComponent.CustomFSM = new MovementFSM();
			movementFSMComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, entity.ID);
		}
	}

	public static void InitAdditiveMovementFSMComponent(World world, Entity entity)
	{
		AdditiveMovementFSMComponent additiveMovementFSMComponent = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (additiveMovementFSMComponent == null)
		{
			additiveMovementFSMComponent = entity.AddComponent<AdditiveMovementFSMComponent, Game>(1);
		}
		if (additiveMovementFSMComponent.CustomFSM == null)
		{
			additiveMovementFSMComponent.CustomFSM = new AdditiveMoveFSM();
			additiveMovementFSMComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, entity.ID);
		}
	}

	public static bool ChangeMoveState(World world, Entity entity, EMoveState newMoveState)
	{
		if (!(entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			return false;
		}
		return combatBasePawnActor.ChangeMoveState(newMoveState);
	}

	public static bool ChangeMoveState(World world, Entity entity, EAdditiveMoveState newMoveState)
	{
		if (!(entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			return false;
		}
		return combatBasePawnActor.ChangeMoveState(newMoveState);
	}

	public static bool ChangeMoveState(World world, Entity entity, int moveConfigId, MoveConfigParam moveConfigParam)
	{
		IUnityAsioService service = world.GetService<IUnityAsioService>(EServiceType.AsioService);
		MoveConfigs moveConfigs = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMoveConfigs.Get(moveConfigId);
		MovementConfigBase movementConfigBase = service.LoadScriptObjectAsset<MovementConfigBase>(moveConfigs.ClientConfigName);
		return ChangeMoveState(world, entity, entity.ID, movementConfigBase);
	}

	public static bool ChangeMoveState(World world, Entity entity, uint casterEntityId, MovementConfigBase movementConfigBase, CustomMovementConfigData customMovementConfigData = null)
	{
		if (movementConfigBase == null || entity == null)
		{
			return false;
		}
		if (world.IsRunningClient() && !entity.IsAutonomousEntity(world))
		{
			return false;
		}
		if (!(entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			return false;
		}
		bool flag = false;
		bool isAutonomous = entity.IsAutonomousEntity(world);
		bool flag2 = false;
		if (movementConfigBase.isAdditiveMove)
		{
			flag = combatBasePawnActor.GetMoveConfigByState((EAdditiveMoveState)movementConfigBase.eMoveState) != null;
			flag2 = IsForceApplyMove((EAdditiveMoveState)movementConfigBase.eMoveState);
		}
		else
		{
			flag = combatBasePawnActor.GetMoveConfigByState((EMoveState)movementConfigBase.eMoveState) != null;
			flag2 = IsForceApplyMove((EMoveState)movementConfigBase.eMoveState);
		}
		if (flag2 && casterEntityId != entity.ID && !combatBasePawnActor.CanBeForceMoved())
		{
			return false;
		}
		if (!flag)
		{
			combatBasePawnActor.AddMoveState(movementConfigBase, isAutonomous);
		}
		combatBasePawnActor.ChangeMoveState(movementConfigBase);
		if (world.IsRunningDedicatedServer() || world.IsRunningSimlateDedicatedServer() || world.IsStandalone)
		{
			if (customMovementConfigData == null)
			{
				customMovementConfigData = GetCustomMovementConfigData(world, entity, movementConfigBase) as CustomDisplacementCurveConfig;
			}
			if (customMovementConfigData != null)
			{
				ServerChangeClientMoveState(world, entity, new BaseMoveStateInfo
				{
					TargetEntityId = entity.ID,
					CasterEntityId = casterEntityId,
					MoveConfigId = movementConfigBase.moveConfigID
				}, customMovementConfigData);
			}
		}
		return true;
	}

	private static bool IsForceApplyMove(EMoveState eMoveState)
	{
		if (eMoveState == EMoveState.MonsterProceduralMove || eMoveState - 11 <= EMoveState.Walk)
		{
			return true;
		}
		return false;
	}

	private static bool IsForceApplyMove(EAdditiveMoveState eMoveState)
	{
		if ((int)eMoveState > 0)
		{
			return (int)eMoveState < 4;
		}
		return false;
	}

	public static CustomMovementConfigData GetCustomMovementConfigData(World world, Entity entity, MovementConfigBase movementConfigBase)
	{
		if (movementConfigBase == null)
		{
			return null;
		}
		if (movementConfigBase.isAdditiveMove)
		{
			return GetCustomMovementConfigData(world, entity, (EAdditiveMoveState)movementConfigBase.eMoveState);
		}
		return GetCustomMovementConfigData(world, entity, (EMoveState)movementConfigBase.eMoveState);
	}

	public static CustomMovementConfigData GetCustomMovementConfigData(World world, Entity entity, EAdditiveMoveState moveState)
	{
		MoveFSMState_Base moveState2 = GetMoveState(entity, moveState);
		if (moveState2 != null)
		{
			return moveState2.CustomMovementConfigData;
		}
		CustomMovementConfigData customMovementConfigData = null;
		customMovementConfigData = CreateCustomMovementConfigData(moveState);
		SetCustomMovementConfigData(world, entity, customMovementConfigData);
		return customMovementConfigData;
	}

	public static CustomMovementConfigData GetCustomMovementConfigData(World world, Entity entity, EMoveState moveState)
	{
		MoveFSMState_Base moveFSMState_Base = (moveFSMState_Base = GetMoveState(entity, moveState));
		if (moveFSMState_Base != null)
		{
			return moveFSMState_Base.CustomMovementConfigData;
		}
		CustomMovementConfigData customMovementConfigData = null;
		customMovementConfigData = CreateCustomMovementConfigData(moveState);
		SetCustomMovementConfigData(world, entity, customMovementConfigData);
		return customMovementConfigData;
	}

	public static bool SetCustomMovementConfigData(World world, Entity entity, CustomMovementConfigData customMovementConfigData)
	{
		if (customMovementConfigData == null)
		{
			return false;
		}
		MoveFSMState_Base moveFSMState_Base = null;
		moveFSMState_Base = ((!customMovementConfigData.isAdditiveMove) ? GetMoveState(entity, (EMoveState)customMovementConfigData.eMoveState) : GetMoveState(entity, (EAdditiveMoveState)customMovementConfigData.eMoveState));
		if (moveFSMState_Base != null)
		{
			moveFSMState_Base.SetCustomMoveConfigData(customMovementConfigData);
			return true;
		}
		return false;
	}

	public static CustomMovementConfigData CreateCustomMovementConfigData(EMoveState eMoveState)
	{
		CustomMovementConfigData customMovementConfigData = null;
		customMovementConfigData = ((eMoveState - 6 > EMoveState.Walk && eMoveState != EMoveState.CommonProceduralMove) ? new CustomMovementConfigData() : new CustomDisplacementCurveConfig());
		if (customMovementConfigData != null)
		{
			customMovementConfigData.eMoveState = (byte)eMoveState;
			customMovementConfigData.isAdditiveMove = false;
		}
		return customMovementConfigData;
	}

	public static CustomMovementConfigData CreateCustomMovementConfigData(EAdditiveMoveState eMoveState)
	{
		CustomMovementConfigData customMovementConfigData = null;
		customMovementConfigData = eMoveState switch
		{
			EAdditiveMoveState.ProceduralMove => new CustomDisplacementCurveConfig(), 
			EAdditiveMoveState.CustomVelocity => new CustomOverrideVelocityMovementConfig(), 
			_ => new CustomMovementConfigData(), 
		};
		if (customMovementConfigData != null)
		{
			customMovementConfigData.eMoveState = (byte)eMoveState;
			customMovementConfigData.isAdditiveMove = true;
		}
		return customMovementConfigData;
	}

	public static MoveFSMState_Base GetMoveState(Entity entity, EAdditiveMoveState moveState)
	{
		AdditiveMovementFSMComponent component = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (component == null)
		{
			return null;
		}
		StateBase<byte> stateBase = component.CustomFSM.TryGetState((byte)moveState);
		if (stateBase == null)
		{
			return null;
		}
		return stateBase as MoveFSMState_Base;
	}

	public static MoveFSMState_Base GetMoveState(Entity entity, EMoveState moveState)
	{
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null || component.CustomFSM == null || !component.CustomFSM.HasInitFSM)
		{
			return null;
		}
		StateBase<byte> stateBase = component.CustomFSM.TryGetState((byte)moveState);
		if (stateBase == null)
		{
			return null;
		}
		return stateBase as MoveFSMState_Base;
	}

	public static MoveFSMState_Base GetCurrentAdditiveMoveState(Entity entity)
	{
		AdditiveMovementFSMComponent component = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (component == null)
		{
			return null;
		}
		StateBase<byte> stateBase = component.CustomFSM.TryGetState(component.CurrentState);
		if (stateBase == null)
		{
			return null;
		}
		return stateBase as MoveFSMState_Base;
	}

	public static MoveFSMState_Base GetCurrentMoveState(Entity entity)
	{
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null || component.CustomFSM == null || !component.CustomFSM.HasInitFSM)
		{
			return null;
		}
		StateBase<byte> stateBase = component.CustomFSM.TryGetState(component.CurrentState);
		if (stateBase == null)
		{
			return null;
		}
		return stateBase as MoveFSMState_Base;
	}
}
