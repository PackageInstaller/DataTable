using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class LerpTransformObstacleItemDataSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	private float _lerpTime;

	public LerpTransformObstacleItemDataSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, ObstacleItemTransformLerpComponent>.value))
	{
	}

	public LerpTransformObstacleItemDataSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, ObstacleItemTransformLerpComponent>.value);
	}

	public void PreExecute()
	{
		_lerpTime = (GetWorld().CurrentFrameCommandFrameInterval + _lerpTime) / 2f;
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			EntityIdentity entityIdentity = entity.ID;
			if (entityIdentity.Usage == EEntityUsage.ClientOnly)
			{
				ObstacleItemDataInfo obstacleItemDataInfoWithEntity = world.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(entity.ID);
				ObstacleItemTransformLerpComponent component = entity.GetComponent<ObstacleItemTransformLerpComponent, Game>();
				if (obstacleItemDataInfoWithEntity != null && component != null)
				{
					component.LastLogicPosition = obstacleItemDataInfoWithEntity.LastFramePosition;
					component.CurrentLogicPosition = obstacleItemDataInfoWithEntity.Position;
					component.ElapsedTime = 0f;
				}
			}
			else if (entityIdentity.Usage == EEntityUsage.Replicated)
			{
				ObstacleItemTransformLerpComponent component2 = entity.GetComponent<ObstacleItemTransformLerpComponent, Game>();
				if (component2 != null && component2.FollowEntityId != 0)
				{
					ClientHandleFollowTargetEntity(entity, component2);
				}
			}
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		MonoLerpPosition(deltaTime);
	}

	private void MonoLerpPosition(float deltaTime)
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		GetWorld();
		Entity[] array = entities;
		for (int i = 0; i < array.Length; i++)
		{
			ObstacleItemTransformLerpComponent component = array[i].GetComponent<ObstacleItemTransformLerpComponent, Game>();
			if (!component.FinishInit)
			{
				break;
			}
			component.ElapsedTime += deltaTime;
			float s = component.ElapsedTime / _lerpTime;
			float3 currentPosition = math.lerp(component.LastLogicPosition, component.CurrentLogicPosition, s);
			component.CurrentPosition = currentPosition;
		}
	}

	private bool ClientHandleFollowTargetEntity(Entity entity, ObstacleItemTransformLerpComponent obstacleItemTransformLerpComponent)
	{
		World world = GetWorld();
		if (obstacleItemTransformLerpComponent.FollowEntityId == 0)
		{
			return false;
		}
		Entity entity2 = world.GetEntity(obstacleItemTransformLerpComponent.FollowEntityId);
		if (entity2 == null)
		{
			return false;
		}
		CombatActor baseCombatActor = entity2.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
		if (baseCombatActor == null)
		{
			return false;
		}
		obstacleItemTransformLerpComponent.LastLogicPosition = obstacleItemTransformLerpComponent.CurrentLogicPosition;
		float3 logicPos = baseCombatActor.GetLogicPos();
		quaternion logicRotation = baseCombatActor.GetLogicRotation();
		float3 followOffset = obstacleItemTransformLerpComponent.FollowOffset;
		obstacleItemTransformLerpComponent.CurrentLogicPosition = logicPos;
		if (!followOffset.Equals(float3.zero))
		{
			obstacleItemTransformLerpComponent.CurrentLogicPosition += math.mul(logicRotation, followOffset);
		}
		obstacleItemTransformLerpComponent.CurrentRotation = logicRotation;
		obstacleItemTransformLerpComponent.ElapsedTime = 0f;
		if (!obstacleItemTransformLerpComponent.FinishInitFollow)
		{
			obstacleItemTransformLerpComponent.LastLogicPosition = obstacleItemTransformLerpComponent.CurrentLogicPosition;
			obstacleItemTransformLerpComponent.ElapsedTime = 0f;
			obstacleItemTransformLerpComponent.FinishInitFollow = true;
		}
		return true;
	}
}
