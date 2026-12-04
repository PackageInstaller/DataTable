using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ObstacleItemManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public ObstacleItemManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOfTags(1023))
	{
	}

	public ObstacleItemManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1023);
	}

	public void Initialize()
	{
	}

	public override void Execute()
	{
		base.Execute();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		AllObstacleItemDataComponent singletonComponent = world.GetSingletonComponent<AllObstacleItemDataComponent>();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			Entity entity = entities[num];
			uint iD = entity.ID;
			ObstacleItemDataInfo obstacleItemDataInfoWithEntity = singletonComponent.GetObstacleItemDataInfoWithEntity(iD);
			if (!PawnUtil.IsAlive(entity))
			{
				MarkObstacleItemRemove(iD, obstacleItemDataInfoWithEntity);
			}
			if (!obstacleItemDataInfoWithEntity.bIsNeedForceRemove)
			{
				HandleObstacleItemSingleEntity(entity, world);
			}
			if (obstacleItemDataInfoWithEntity.bIsNeedForceRemove)
			{
				singletonComponent.RemoveObstacleItemDataInfoWithEntity(iD);
				world.DestroyEntity(entity);
			}
		}
	}

	private void HandleObstacleItemSingleEntity(Entity ObstacleItemEntity, World world)
	{
		uint iD = ObstacleItemEntity.ID;
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		ObstacleItemDataInfo obstacleItemDataInfoWithEntity = world.GetSingletonComponent<AllObstacleItemDataComponent>().GetObstacleItemDataInfoWithEntity(iD);
		obstacleItemDataInfoWithEntity.Duration -= currentFrameCommandFrameInterval;
		Entity entity = world.GetEntity(obstacleItemDataInfoWithEntity.OwnerId);
		if (entity == null || entity.HasTag(17))
		{
			MarkObstacleItemRemove(iD, obstacleItemDataInfoWithEntity);
		}
		if (obstacleItemDataInfoWithEntity.FollowTarget != 0)
		{
			HandleFollowEntity(ObstacleItemEntity, obstacleItemDataInfoWithEntity);
		}
		HandleObstacleItemNetCompData(ObstacleItemEntity, world, obstacleItemDataInfoWithEntity);
		if (obstacleItemDataInfoWithEntity.Duration <= 0f)
		{
			MarkObstacleItemRemove(iD, obstacleItemDataInfoWithEntity);
		}
	}

	private void MarkObstacleItemRemove(uint ObstacleItemEntityID, ObstacleItemDataInfo dynData)
	{
		dynData.bIsNeedForceRemove = true;
	}

	private void HandleObstacleItemNetCompData(Entity obstacleEntity, World world, ObstacleItemDataInfo dynData)
	{
		ObstacleItemNetDataComponent component = obstacleEntity.GetComponent<ObstacleItemNetDataComponent, Game>();
		component.Position = dynData.Position;
		component.Rotation = dynData.Rotation;
	}

	private void HandleObstacleItemOnCreate(uint ObstacleItemEntityID, World world)
	{
	}

	private void HandleFollowEntity(Entity ObstacleItem, ObstacleItemDataInfo dynData)
	{
		Entity entity = GetWorld().GetEntity(dynData.FollowTarget);
		if (entity != null)
		{
			CombatActor baseCombatActor = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
			float3 logicPos = baseCombatActor.GetLogicPos();
			quaternion logicRotation = baseCombatActor.GetLogicRotation();
			dynData.LastFramePosition = dynData.Position;
			dynData.LastFrameRotation = dynData.Rotation;
			dynData.Position = logicPos;
			dynData.Rotation = logicRotation;
			if (!dynData.FollowOffset.Equals(float3.zero))
			{
				dynData.Position += math.mul(logicRotation, dynData.FollowOffset);
			}
			ObstacleItem.GetComponent<TransformPositionComponent, Game>().LogicPosition = dynData.Position;
		}
	}
}
