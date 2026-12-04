using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.Math;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace Flux;

public static class TransformTypeHelper
{
	public static void SetLocationAndRotation(XCEventsRunnerContext context, ETransformType transformType, Transform objBeenSet, Transform owner, SkillOwner skillOwner, Vector3 location, Vector3 rotationEuler, string firePointName = "", EContextEventBehavior contextEventBehavior = EContextEventBehavior.None)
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
			GameObject firePoint2 = GetFirePoint(skillOwner, firePointName);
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
			GameObject firePoint = GetFirePoint(skillOwner, firePointName);
			if (firePoint != null)
			{
				objBeenSet.position = location;
				objBeenSet.rotation = Quaternion.Euler(rotationEuler);
				objBeenSet.SetParent(firePoint.transform, worldPositionStays: true);
				_ = firePoint.transform.position;
				_ = firePoint.transform.rotation;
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

	public static GameObject GetFirePoint(SkillOwner skillOwner, string firePointName = "")
	{
		IViewExtend obj = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId).GetEntityActor<IEntityActor>() as IViewExtend;
		if (string.IsNullOrEmpty(firePointName))
		{
			firePointName = "FirePoint";
		}
		return obj.GetByName(firePointName);
	}

	public static void GetTransformInfo(XCEventsRunnerContext context, ESpawnPositionType spawnPositionType, ESpawnRotationType spawnRotationType, ETargetPositionType targetPositionType, Transform owner, SkillOwner skillOwner, Vector3 startLocation, Vector3 startRotationEuler, Vector3 targetLocation, Vector3 targetRotationEuler, out Vector3 location, out Vector3 rotationEuler, out Vector3 optionalTargetPosition, out uint optionalTargetEntityId, string firePointName = "", int spawnPointDistributionId = 0, int targetPointDistributionId = 0, int spawnSelectPoint = -1, int targetSelectPoint = -1, EContextEventBehavior contextEventBehavior = EContextEventBehavior.None)
	{
		location = startLocation;
		rotationEuler = startRotationEuler;
		Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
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
			if (PointDistributionUtils.GetPointDistribution(skillOwner.OwnerWorld, skillOwner.OwnerEntityId, skillOwner.OwnerEntityId, spawnPointDistributionId, out var point, spawnSelectPoint))
			{
				location = point.WorldPosition.ToVector3();
			}
			break;
		}
		case ESpawnPositionType.CurrentTarget:
			location = GetCurrentTargetPosition(component, skillOwner, entityActor);
			break;
		case ESpawnPositionType.PointDistributionData:
		{
			if (context.TryGetPointList(spawnPointDistributionId, out var list) && spawnSelectPoint > 0)
			{
				location = list.get_Item(math.clamp(spawnSelectPoint - 1, 0, list.Count)).WorldPosition.ToVector3();
			}
			break;
		}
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
				Entity entity2 = skillOwner?.OwnerWorld?.GetEntity(component.CurrentTargetEntityId);
				optionalTargetEntityId = component.CurrentTargetEntityId;
				if (entity2 != null)
				{
					IEntityActor entityActor2 = entity2.GetEntityActor<IEntityActor>();
					if (entityActor2 is IViewExtend viewExtend2)
					{
						GameObject logicGameObject = viewExtend2.GetLogicGameObject();
						if ((bool)logicGameObject)
						{
							Vector3 center = MonoUtility.GetCenter(logicGameObject);
							optionalTargetPosition = center;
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
		switch (contextEventBehavior)
		{
		case EContextEventBehavior.ReadTargetPoint:
			optionalTargetPosition = context.TargetPoint;
			optionalTargetEntityId = context.TargetEntityId;
			if (spawnRotationType == ESpawnRotationType.CurrentTarget)
			{
				rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
			}
			break;
		case EContextEventBehavior.ReadPointDistributionItr:
		{
			if (context.GetPointDistributionPoint(out var pointWrapper2))
			{
				optionalTargetPosition = pointWrapper2.WorldPosition.ToVector3();
				optionalTargetEntityId = pointWrapper2.OptionalCenterTargetEntityId;
				if (spawnRotationType == ESpawnRotationType.CurrentTarget)
				{
					rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
				}
			}
			break;
		}
		default:
			switch (targetPositionType)
			{
			case ETargetPositionType.CurrentTarget:
			{
				if (AIUtility.IsValidLocation(optionalTargetPosition.ToFloat3()) || component == null)
				{
					break;
				}
				Entity entity3 = skillOwner?.OwnerWorld?.GetEntity(component.CurrentTargetEntityId);
				optionalTargetEntityId = component.CurrentTargetEntityId;
				if (entity3 != null)
				{
					IEntityActor entityActor4 = entity3.GetEntityActor<IEntityActor>();
					if (entityActor4 is IViewExtend viewExtend3)
					{
						GameObject logicGameObject3 = viewExtend3.GetLogicGameObject();
						if ((bool)logicGameObject3)
						{
							Vector3 center2 = MonoUtility.GetCenter(logicGameObject3);
							optionalTargetPosition = center2;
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
				if (PointDistributionUtils.GetPointDistribution(skillOwner.OwnerWorld, skillOwner.OwnerEntityId, component.CurrentTargetEntityId, targetPointDistributionId, out var point2, targetSelectPoint))
				{
					optionalTargetPosition = point2.WorldPosition.ToVector3();
					optionalTargetEntityId = point2.OptionalCenterTargetEntityId;
					float num = AIViewUtility.GetHeight(skillOwner.OwnerWorld.GetEntity(optionalTargetEntityId)) * 0.75f;
					optionalTargetPosition += Vector3.up * num;
					rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
				}
				break;
			}
			case ETargetPositionType.PointDistributionData:
			{
				if (context.TryGetPointList(targetPointDistributionId, out var list2) && targetSelectPoint > 0)
				{
					PointWrapper pointWrapper = list2.get_Item(math.clamp(targetSelectPoint - 1, 0, list2.Count));
					optionalTargetPosition = pointWrapper.WorldPosition.ToVector3();
					optionalTargetEntityId = pointWrapper.OptionalCenterTargetEntityId;
				}
				break;
			}
			case ETargetPositionType.WorldPos:
				optionalTargetPosition = targetLocation;
				optionalTargetEntityId = 0u;
				break;
			}
			break;
		}
		if (contextEventBehavior == EContextEventBehavior.SaveTargetPoint)
		{
			context.TargetPoint = optionalTargetPosition;
			context.TargetEntityId = optionalTargetEntityId;
		}
		if (spawnRotationType == ESpawnRotationType.None)
		{
			rotationEuler = Quaternion.LookRotation((optionalTargetPosition - location).normalized).eulerAngles;
		}
	}

	public static void GetLocationAndRotation(XCEventsRunnerContext context, ETransformType transformType, Transform owner, SkillOwner skillOwner, Vector3 startLocation, Vector3 startRotationEuler, out Vector3 location, out Vector3 rotationEuler, out Vector3 optionalTargetPosition, out uint optionalTargetEntityId, string firePointName = "", int pointDistributionId = 0, EContextEventBehavior contextEventBehavior = EContextEventBehavior.None)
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
			switch (contextEventBehavior)
			{
			case EContextEventBehavior.ReadTargetPoint:
				location = context.TargetPoint;
				break;
			case EContextEventBehavior.ReadPointDistributionItr:
			{
				if (context.GetPointDistributionPoint(out var pointWrapper3))
				{
					location = pointWrapper3.WorldPosition.ToVector3();
				}
				break;
			}
			default:
				location = owner.TransformPoint(startLocation);
				break;
			}
			if (EContextEventBehavior.SaveTargetPoint == contextEventBehavior)
			{
				context.TargetPoint = location;
			}
			AIReplicationStateComponent component2 = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId).GetComponent<AIReplicationStateComponent>();
			if (component2 != null)
			{
				optionalTargetEntityId = component2.CurrentTargetEntityId;
				Entity entity2 = skillOwner.OwnerWorld.GetEntity(optionalTargetEntityId);
				if (entity2 != null && entity2.GetEntityActor<IEntityActor>() is ITransformView transformView)
				{
					optionalTargetPosition = transformView.GetPosition().ToVector3();
				}
			}
			break;
		}
		case ETransformType.WorldPos:
			rotationEuler = owner.eulerAngles + startRotationEuler;
			switch (contextEventBehavior)
			{
			case EContextEventBehavior.ReadTargetPoint:
				location = context.TargetPoint;
				break;
			case EContextEventBehavior.ReadPointDistributionItr:
			{
				if (context.GetPointDistributionPoint(out var pointWrapper2))
				{
					location = pointWrapper2.WorldPosition.ToVector3();
				}
				break;
			}
			default:
				location = startLocation;
				break;
			}
			if (EContextEventBehavior.SaveTargetPoint == contextEventBehavior)
			{
				context.TargetPoint = location;
			}
			break;
		case ETransformType.InitByFirePoint:
		case ETransformType.FollowFirePoint:
		case ETransformType.PointDistributeAsTargetAndFirePointAsStart:
		case ETransformType.FollowFirePointOffset:
		{
			Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
			AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent>();
			IEntityActor entityActor = ((entity != null) ? entity.GetEntityActor<IEntityActor>() : null);
			if (entityActor != null)
			{
				IViewExtend viewExtend = entityActor as IViewExtend;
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
						_ = byName.transform.rotation.eulerAngles;
						location = position;
						if (contextEventBehavior != EContextEventBehavior.ReadTargetPoint)
						{
							if (transformType == ETransformType.PointDistributeAsTargetAndFirePointAsStart)
							{
								if (PointDistributionUtils.GetRandomPoint(skillOwner.OwnerWorld, skillOwner.OwnerEntityId, pointDistributionId, out var outPoint))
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
						}
						else if (contextEventBehavior == EContextEventBehavior.ReadPointDistributionItr)
						{
							if (context.GetPointDistributionPoint(out var pointWrapper))
							{
								optionalTargetPosition = pointWrapper.WorldPosition.ToVector3();
								optionalTargetEntityId = pointWrapper.OptionalCenterTargetEntityId;
							}
						}
						else
						{
							optionalTargetPosition = context.TargetPoint;
						}
						if (!AIUtility.IsValidLocation(optionalTargetPosition.ToFloat3()))
						{
							optionalTargetPosition = byName.transform.forward + position;
						}
						rotationEuler = Quaternion.LookRotation((optionalTargetPosition - position).normalized).eulerAngles;
					}
				}
			}
			if (EContextEventBehavior.SaveTargetPoint == contextEventBehavior)
			{
				context.TargetPoint = optionalTargetPosition;
			}
			break;
		}
		}
	}

	public static Vector3 GetCurrentTargetPosition(AIReplicationStateComponent combatComponent, SkillOwner skillOwner, IEntityActor entityActor)
	{
		Vector3 result = AIUtility.InvalidLocation.ToVector3();
		if (combatComponent == null || skillOwner.OwnerWorld == null)
		{
			return result;
		}
		Entity entity = skillOwner.OwnerWorld.GetEntity(combatComponent.CurrentTargetEntityId);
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
