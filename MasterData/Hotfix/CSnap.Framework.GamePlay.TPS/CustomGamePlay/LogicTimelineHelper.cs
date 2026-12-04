using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

public static class LogicTimelineHelper
{
	public static bool TryGetOwnerTransForm(World OwnerWorld, uint OwnerEntityID, out Transform ownerTF)
	{
		ownerTF = null;
		IEntityActor entityActor = OwnerWorld.GetEntity(OwnerEntityID).GetEntityActor<IEntityActor>();
		if (OwnerWorld.IsRunningClient() || OwnerWorld.IsStandalone)
		{
			if (!(entityActor is IViewExtend viewExtend))
			{
				return false;
			}
			ownerTF = viewExtend.GetLogicGameObject().transform;
		}
		else
		{
			EntityActor entityActor2 = entityActor as EntityActor;
			if (entityActor2 == null)
			{
				return false;
			}
			ownerTF = entityActor2.CachedTransform;
		}
		return true;
	}

	public static void SetLocationAndRotation(ETransformType transformType, Transform objBeenSet, Transform owner, World OwnerWorld, uint OwnerEntityID, Vector3 location, Vector3 rotationEuler, string firePointName = "")
	{
		if (null == objBeenSet)
		{
			return;
		}
		switch (transformType)
		{
		case ETransformType.FollowOwner:
			objBeenSet.eulerAngles = rotationEuler;
			objBeenSet.position = location;
			objBeenSet.SetParent(owner, worldPositionStays: true);
			break;
		case ETransformType.InitByOwner:
		case ETransformType.WorldPos:
		case ETransformType.InitByFirePoint:
		case ETransformType.PointDistributeAsTargetAndFirePointAsStart:
			objBeenSet.eulerAngles = rotationEuler;
			objBeenSet.position = location;
			break;
		case ETransformType.FollowFirePoint:
		{
			GameObject firePoint2 = GetFirePoint(OwnerWorld, OwnerEntityID, firePointName);
			if (firePoint2 != null)
			{
				Vector3 position = firePoint2.transform.position;
				objBeenSet.position = position;
				objBeenSet.rotation = firePoint2.transform.rotation;
				objBeenSet.SetParent(firePoint2.transform, worldPositionStays: true);
			}
			else
			{
				objBeenSet.position = Vector3.zero;
				objBeenSet.rotation = Quaternion.identity;
			}
			break;
		}
		case ETransformType.FollowFirePointOffset:
		{
			GameObject firePoint = GetFirePoint(OwnerWorld, OwnerEntityID, firePointName);
			if (firePoint != null)
			{
				objBeenSet.position = location;
				objBeenSet.rotation = Quaternion.Euler(rotationEuler);
				objBeenSet.SetParent(firePoint.transform, worldPositionStays: true);
			}
			else
			{
				objBeenSet.position = Vector3.zero;
				objBeenSet.rotation = Quaternion.identity;
			}
			break;
		}
		}
	}

	public static GameObject GetFirePoint(World OwnerWorld, uint OwnerEntityID, string firePointName = "")
	{
		IViewExtend obj = OwnerWorld.GetEntity(OwnerEntityID).GetEntityActor<IEntityActor>() as IViewExtend;
		if (string.IsNullOrEmpty(firePointName))
		{
			firePointName = "FirePoint";
		}
		return obj.GetByName(firePointName);
	}

	public static void GetTransformInfo(ESpawnPositionType spawnPositionType, ESpawnRotationType spawnRotationType, ETargetPositionType targetPositionType, Transform owner, World OwnerWorld, uint OwnerEntityId, Vector3 startLocation, Vector3 startRotationEuler, Vector3 targetLocation, Vector3 targetRotationEuler, out Vector3 location, out Vector3 rotationEuler, out Vector3 optionalTargetPosition, out uint optionalTargetEntityId, string firePointName = "", int spawnPointDistributionId = 0, int targetPointDistributionId = 0)
	{
		location = startLocation;
		rotationEuler = startRotationEuler;
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		optionalTargetEntityId = 0u;
		optionalTargetPosition = AIUtility.InvalidLocation.ToVector3();
		if (entity == null)
		{
			return;
		}
		AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent>();
		IEntityActor entityActor = entity.GetEntityActor<IEntityActor>();
		IViewExtend viewExtend = entityActor as IViewExtend;
		_ = Vector3.zero;
		switch (spawnPositionType)
		{
		case ESpawnPositionType.InitByOwner:
		case ESpawnPositionType.FollowOwner:
			location = owner.TransformPoint(startLocation);
			break;
		case ESpawnPositionType.WorldPos:
			location = startLocation;
			break;
		case ESpawnPositionType.InitByFirePoint:
		case ESpawnPositionType.FollowFirePoint:
			if (entityActor == null)
			{
				break;
			}
			if (string.IsNullOrEmpty(firePointName))
			{
				firePointName = "FirePoint";
			}
			if (viewExtend != null)
			{
				GameObject byName = viewExtend.GetByName(firePointName);
				if (byName != null)
				{
					Vector3 position = byName.transform.position;
					location = position;
				}
				else
				{
					location = viewExtend.GetLogicGameObject().transform.position;
				}
			}
			break;
		case ESpawnPositionType.PointDistribution:
		{
			if (PointDistributionUtils.GetRandomPoint(OwnerWorld, OwnerEntityId, spawnPointDistributionId, out var outPoint))
			{
				location = outPoint.WorldPosition.ToVector3();
			}
			break;
		}
		case ESpawnPositionType.CurrentTarget:
			location = GetCurrentTargetPosition(component, OwnerWorld, entityActor);
			break;
		}
		switch (spawnRotationType)
		{
		case ESpawnRotationType.CustomByOwner:
			rotationEuler = owner.eulerAngles + startRotationEuler;
			break;
		case ESpawnRotationType.WorldRotation:
			rotationEuler = startRotationEuler;
			break;
		case ESpawnRotationType.CustomByFirePoint:
		{
			if (entityActor == null)
			{
				break;
			}
			if (string.IsNullOrEmpty(firePointName))
			{
				firePointName = "FirePoint";
			}
			if (viewExtend == null)
			{
				break;
			}
			GameObject byName2 = viewExtend.GetByName(firePointName);
			if (byName2 != null)
			{
				rotationEuler = byName2.transform.rotation.eulerAngles;
				break;
			}
			GameObject logicGameObject2 = viewExtend.GetLogicGameObject();
			if ((bool)logicGameObject2)
			{
				rotationEuler = logicGameObject2.transform.rotation.eulerAngles;
			}
			break;
		}
		case ESpawnRotationType.CurrentTarget:
			if (component != null)
			{
				Entity entity2 = OwnerWorld?.GetEntity(component.CurrentTargetEntityId);
				optionalTargetEntityId = component.CurrentTargetEntityId;
				if (entity2 != null)
				{
					IEntityActor entityActor2 = entity2.GetEntityActor<IEntityActor>();
					if (entityActor2 is IViewExtend viewExtend2)
					{
						GameObject logicGameObject = viewExtend2.GetLogicGameObject();
						if ((bool)logicGameObject)
						{
							float height = AIViewUtility.GetHeight(entity2);
							optionalTargetPosition = logicGameObject.transform.position + height * Vector3.up / 2f;
						}
					}
					else if (entityActor2 != null && entityActor2 is EntityActor entityActor3)
					{
						optionalTargetPosition = entityActor3.transform.position;
					}
				}
				else if (entityActor != null && entityActor is IController controller)
				{
					float3 focalPoint = controller.GetFocalPoint();
					optionalTargetPosition = focalPoint.ToVector3();
					optionalTargetEntityId = 0u;
				}
			}
			rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
			break;
		}
		switch (targetPositionType)
		{
		case ETargetPositionType.CurrentTarget:
		{
			if (AIUtility.IsValidLocation(optionalTargetPosition.ToFloat3()) || component == null)
			{
				break;
			}
			Entity entity3 = OwnerWorld?.GetEntity(component.CurrentTargetEntityId);
			optionalTargetEntityId = component.CurrentTargetEntityId;
			if (entity3 != null)
			{
				IEntityActor entityActor4 = entity3.GetEntityActor<IEntityActor>();
				if (entityActor4 is IViewExtend viewExtend3)
				{
					GameObject logicGameObject3 = viewExtend3.GetLogicGameObject();
					if ((bool)logicGameObject3)
					{
						Vector3 center = MonoUtility.GetCenter(logicGameObject3);
						optionalTargetPosition = center;
					}
				}
				else if (entityActor4 != null && entityActor4 is EntityActor entityActor5)
				{
					optionalTargetPosition = entityActor5.transform.position;
				}
			}
			else if (entityActor != null && entityActor is IController controller2)
			{
				float3 focalPoint2 = controller2.GetFocalPoint();
				optionalTargetPosition = focalPoint2.ToVector3();
				optionalTargetEntityId = 0u;
			}
			break;
		}
		case ETargetPositionType.InitByOwner:
			optionalTargetPosition = owner.TransformPoint(targetLocation);
			optionalTargetEntityId = 0u;
			break;
		case ETargetPositionType.PointDistribution:
		{
			if (PointDistributionUtils.GetPointDistribution(OwnerWorld, OwnerEntityId, component.CurrentTargetEntityId, targetPointDistributionId, out var point))
			{
				optionalTargetPosition = point.WorldPosition.ToVector3();
				optionalTargetEntityId = point.OptionalCenterTargetEntityId;
				float num = AIViewUtility.GetHeight(OwnerWorld.GetEntity(optionalTargetEntityId)) * 0.75f;
				optionalTargetPosition += Vector3.up * num;
				rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
			}
			break;
		}
		case ETargetPositionType.WorldPos:
			optionalTargetPosition = targetLocation;
			optionalTargetEntityId = 0u;
			break;
		}
	}

	public static void GetLocationAndRotation(ETransformType transformType, Transform owner, World OwnerWorld, uint OwnerEntityId, Vector3 startLocation, Vector3 startRotationEuler, out Vector3 location, out Vector3 rotationEuler, out Vector3 optionalTargetPosition, out uint optionalTargetEntityId, string firePointName = "", int pointDistributionId = 0)
	{
		location = startLocation;
		rotationEuler = startRotationEuler;
		optionalTargetEntityId = 0u;
		optionalTargetPosition = AIUtility.InvalidLocation.ToVector3();
		switch (transformType)
		{
		case ETransformType.InitByOwner:
		case ETransformType.FollowOwner:
		{
			rotationEuler = owner.eulerAngles + startRotationEuler;
			location = owner.TransformPoint(startLocation);
			AIReplicationStateComponent component2 = OwnerWorld.GetEntity(OwnerEntityId).GetComponent<AIReplicationStateComponent>();
			if (component2 == null)
			{
				break;
			}
			optionalTargetEntityId = component2.CurrentTargetEntityId;
			Entity entity2 = OwnerWorld.GetEntity(optionalTargetEntityId);
			if (entity2 != null)
			{
				if (entity2.GetEntityActor<IEntityActor>() is ITransformView transformView)
				{
					optionalTargetPosition = transformView.GetPosition().ToVector3();
				}
			}
			else
			{
				optionalTargetPosition = location;
			}
			break;
		}
		case ETransformType.WorldPos:
			rotationEuler = owner.eulerAngles + startRotationEuler;
			location = startLocation;
			break;
		case ETransformType.InitByFirePoint:
		case ETransformType.FollowFirePoint:
		case ETransformType.PointDistributeAsTargetAndFirePointAsStart:
		case ETransformType.FollowFirePointOffset:
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
			entity.GetComponent<AICombatComponent>();
			AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent>();
			IEntityActor entityActor = ((entity != null) ? entity.GetEntityActor<IEntityActor>() : null);
			if (entityActor == null)
			{
				break;
			}
			IViewExtend viewExtend = entityActor as IViewExtend;
			if (string.IsNullOrEmpty(firePointName))
			{
				firePointName = "FirePoint";
			}
			if (viewExtend == null)
			{
				break;
			}
			GameObject byName = viewExtend.GetByName(firePointName);
			if (!(byName != null))
			{
				break;
			}
			Vector3 position = byName.transform.position;
			_ = byName.transform.rotation.eulerAngles;
			location = position;
			if (transformType == ETransformType.PointDistributeAsTargetAndFirePointAsStart)
			{
				if (PointDistributionUtils.GetRandomPoint(OwnerWorld, OwnerEntityId, pointDistributionId, out var outPoint))
				{
					optionalTargetPosition = outPoint.WorldPosition.ToVector3();
					optionalTargetEntityId = outPoint.OptionalCenterTargetEntityId;
				}
			}
			else
			{
				optionalTargetPosition = (entity.GetEntityActor<IEntityActor>() as IController)?.GetFocalPoint().ToVector3() ?? Vector3.zero;
				optionalTargetEntityId = component.CurrentTargetEntityId;
			}
			if (!AIUtility.IsValidLocation(optionalTargetPosition.ToFloat3()))
			{
				optionalTargetPosition = byName.transform.forward + position;
			}
			rotationEuler = Quaternion.LookRotation((optionalTargetPosition - position).normalized).eulerAngles;
			break;
		}
		}
	}

	public static Vector3 GetCurrentTargetPosition(AIReplicationStateComponent replicationStateComponent, World OwnerWorld, IEntityActor entityActor)
	{
		Vector3 result = AIUtility.InvalidLocation.ToVector3();
		if (replicationStateComponent == null || OwnerWorld == null)
		{
			return result;
		}
		Entity entity = OwnerWorld.GetEntity(replicationStateComponent.CurrentTargetEntityId);
		if (entity != null)
		{
			IEntityActor entityActor2 = entity.GetEntityActor<IEntityActor>();
			if (entityActor2 is IViewExtend viewExtend)
			{
				result = viewExtend.GetLogicGameObject().transform.position;
			}
			else if (entityActor2 != null && entityActor2 is EntityActor entityActor3)
			{
				result = entityActor3.transform.position;
			}
		}
		else if (entityActor != null && entityActor is IController controller)
		{
			result = controller.GetFocalPoint().ToVector3();
		}
		return result;
	}
}
