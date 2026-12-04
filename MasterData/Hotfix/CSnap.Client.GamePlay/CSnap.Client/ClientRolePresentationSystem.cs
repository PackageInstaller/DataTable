using CSnap.Core;
using CSnap.Gameplay;
using Cinemachine;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientRolePresentationSystem : MonoUpdateSystemBase<Game>
{
	public ClientRolePresentationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, RolePresentationComponent>.value);
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (deltaTime != 0f)
		{
			World world = GetWorld();
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			float timeScale = world.GetSingletonComponent<TimeScaleComponent>().TimeScale;
			float deltaTime2 = deltaTime * timeScale;
			UpdateEntitiesPresentation(world, entities, deltaTime2);
		}
	}

	private void UpdateEntitiesPresentation(World world, Entity[] entities, float deltaTime)
	{
		foreach (Entity entity in entities)
		{
			EntityActor entityActor = world.GetEntityActor<EntityActor>(entity);
			if (entityActor == null || !(entityActor is IRolePresentationExtend { LogicRoot: var logicRoot, PresentationRoot: var presentationRoot } rolePresentationExtend) || presentationRoot == null || logicRoot == null)
			{
				continue;
			}
			bool flag = entity.IsAutonomousEntity(world);
			RolePresentationComponent component = entity.GetComponent<RolePresentationComponent, Game>();
			VelocityComponent component2 = entity.GetComponent<VelocityComponent, Game>();
			if (component2 == null)
			{
				continue;
			}
			Vector3 vector = component2.ActualVelocity.ToVector3();
			CarriedByComponent component3 = entity.GetComponent<CarriedByComponent, Game>();
			if (component3 != null && component3.CarrierEntityID != 0 && component2.IsGrounded)
			{
				component.lerpMode = ELerpMode.Stop;
			}
			else
			{
				component.lerpMode = ((!flag) ? ELerpMode.ForceBind : ELerpMode.SmoothDamp);
			}
			if (component.lerpMode != ELerpMode.Stop)
			{
				Quaternion customRotation = Quaternion.identity;
				if (flag)
				{
					customRotation = entity.GetComponent<TransformRotationComponent, Game>().LogicRotation.ToQuaternion();
				}
				Quaternion additiveRotation = Quaternion.identity;
				AnimationDataComponent component4 = entity.GetComponent<AnimationDataComponent, Game>();
				if (component4 != null)
				{
					additiveRotation = Quaternion.Euler(component4.currentAdditiveRotation.ToVector3());
				}
				UpdatePresentationRoot(logicRoot, presentationRoot, component, deltaTime, vector, customRotation, additiveRotation, flag);
			}
			rolePresentationExtend.AfterPresentationRootUpdate(vector, deltaTime);
		}
	}

	private void UpdatePresentationRoot(Transform logicRoot, Transform presentationRoot, RolePresentationComponent rolePresentationComponent, float deltaTime, Vector3 velocity, Quaternion customRotation, Quaternion additiveRotation, bool isAutonomous)
	{
		Vector3 position = logicRoot.position;
		Quaternion quaternion2 = logicRoot.rotation;
		bool ignoreLerpOnY = rolePresentationComponent.ignoreLerpOnY;
		ELerpMode lerpMode = rolePresentationComponent.lerpMode;
		float maxDiffer = rolePresentationComponent.maxDiffer;
		float rotationFollowSpeed = rolePresentationComponent.rotationFollowSpeed;
		float positionFollowSpeed = rolePresentationComponent.positionFollowSpeed;
		float maxSpeed = rolePresentationComponent.maxSpeed;
		Vector3 currentVelocity = rolePresentationComponent.curVelocity.ToVector3();
		float positionLerpTime = rolePresentationComponent.positionLerpTime;
		if (customRotation != Quaternion.identity)
		{
			quaternion2 = customRotation;
		}
		quaternion2 *= additiveRotation;
		if (ignoreLerpOnY)
		{
			Vector3 position2 = presentationRoot.position;
			position2.y = position.y;
			presentationRoot.position = position2;
		}
		if (lerpMode == ELerpMode.ForceBind)
		{
			presentationRoot.position = position;
			presentationRoot.rotation = quaternion2;
			return;
		}
		Vector3 position3 = presentationRoot.position;
		Vector3 vector = position - presentationRoot.position;
		if (vector.magnitude > maxDiffer)
		{
			presentationRoot.position = position;
			return;
		}
		presentationRoot.rotation = Quaternion.Slerp(presentationRoot.rotation, quaternion2, rotationFollowSpeed * deltaTime);
		switch (lerpMode)
		{
		case ELerpMode.Velocity:
		{
			float num = velocity.magnitude;
			float num2 = vector.magnitude / deltaTime;
			if (num2 < 0.0001f)
			{
				return;
			}
			if (num < 0.0001f)
			{
				presentationRoot.position = Vector3.SmoothDamp(presentationRoot.position, position, ref currentVelocity, positionLerpTime, maxSpeed, deltaTime);
			}
			else
			{
				if (num > num2)
				{
					deltaTime *= num2 / num;
					num = num2;
				}
				presentationRoot.position += num * vector.normalized * deltaTime;
				currentVelocity = (presentationRoot.position - position3) / deltaTime;
			}
			if (isAutonomous)
			{
				CinemachineCore.UniformDeltaTimeOverride = deltaTime;
			}
			break;
		}
		case ELerpMode.SmoothDamp:
			presentationRoot.position = Vector3.SmoothDamp(presentationRoot.position, position, ref currentVelocity, positionLerpTime, maxSpeed, deltaTime);
			break;
		case ELerpMode.FollowSpeed:
			presentationRoot.position = Vector3.Lerp(presentationRoot.position, position, positionFollowSpeed * deltaTime);
			currentVelocity = (presentationRoot.position - position3) / deltaTime;
			break;
		case ELerpMode.LerpTime:
			presentationRoot.position = MathUtil.Lerp(presentationRoot.position, position, positionLerpTime, deltaTime);
			currentVelocity = (presentationRoot.position - position3) / deltaTime;
			break;
		}
		rolePresentationComponent.curVelocity = currentVelocity.ToFloat3();
	}
}
