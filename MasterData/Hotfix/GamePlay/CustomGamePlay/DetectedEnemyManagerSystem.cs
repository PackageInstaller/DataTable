#define LOG_WARNING
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class DetectedEnemyManagerSystem : ExecuteSystemBase<Game>
{
	public DetectedEnemyManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOfTags(52))
	{
	}

	public DetectedEnemyManagerSystem()
		: base((IMatcher)null)
	{
		Log.Warning("[DetectedEnemyManagerSystem] System Init");
		m_Matcher = Matcher.AllOfTags(52);
	}

	public override void Execute()
	{
		base.Execute();
		World world = GetWorld();
		AllDetectedEnemyDataComponent singletonComponent = world.GetSingletonComponent<AllDetectedEnemyDataComponent>();
		for (int num = singletonComponent.AllDetectedEnemyEntity.Count - 1; num >= 0; num--)
		{
			uint num2 = singletonComponent.AllDetectedEnemyEntity[num];
			DetectedEnemyDataInfo detectedEnemyDataInfoWithEntity = singletonComponent.GetDetectedEnemyDataInfoWithEntity(num2);
			HandleDetectedEnemySingleEntity(num2, world);
			if (detectedEnemyDataInfoWithEntity.bIsNeedRemove)
			{
				Log.Warning($"[DetectedEnemyManagerSystem] {num2} Remove from list");
				singletonComponent.RemoveDetectedEnemyDataInfoWithEntity(num2);
			}
		}
		for (int i = 0; i < singletonComponent.AllDetectedEnemyEntity.Count; i++)
		{
			uint num3 = singletonComponent.AllDetectedEnemyEntity[i];
			singletonComponent.GetDetectedEnemyDataInfoWithEntity(num3);
			Entity entity = world.GetEntity(num3);
			if (EntityNeedTag(world, singletonComponent, entity) && !entity.HasTag(52))
			{
				Log.Warning($"[DetectedEnemyManagerSystem] {entity.ID} AddTag DetectedEnemyTag");
				entity.AddTag(52);
			}
		}
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		for (int num4 = entities.Length - 1; num4 >= 0; num4--)
		{
			Entity entity2 = entities[num4];
			if (!EntityNeedTag(world, singletonComponent, entity2))
			{
				Log.Warning($"[DetectedEnemyManagerSystem] {entity2.ID} RemoveTag DetectedEnemyTag");
				entity2.RemoveTag(52);
			}
		}
	}

	private bool EntityNeedTag(World world, AllDetectedEnemyDataComponent component, Entity entity)
	{
		if (entity == null || component == null || world == null)
		{
			return false;
		}
		DetectedEnemyDataInfo detectedEnemyDataInfoWithEntity = component.GetDetectedEnemyDataInfoWithEntity(entity.ID);
		if (detectedEnemyDataInfoWithEntity == null)
		{
			return false;
		}
		if (!CameraUtil.IsCameraOwnerEntity(world, detectedEnemyDataInfoWithEntity.CasterId))
		{
			return false;
		}
		return true;
	}

	private void HandleDetectedEnemySingleEntity(uint DetectedEnemyEntityID, World world)
	{
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		DetectedEnemyDataInfo detectedEnemyDataInfoWithEntity = world.GetSingletonComponent<AllDetectedEnemyDataComponent>().GetDetectedEnemyDataInfoWithEntity(DetectedEnemyEntityID);
		detectedEnemyDataInfoWithEntity.TimePassed += currentFrameCommandFrameInterval;
		if (detectedEnemyDataInfoWithEntity.TimePassed >= detectedEnemyDataInfoWithEntity.Duration)
		{
			MarkDetectedEnemyRemove(DetectedEnemyEntityID, detectedEnemyDataInfoWithEntity);
		}
	}

	private void MarkDetectedEnemyRemove(uint DetectedEnemyEntityID, DetectedEnemyDataInfo dynData)
	{
		dynData.bIsNeedRemove = true;
	}
}
