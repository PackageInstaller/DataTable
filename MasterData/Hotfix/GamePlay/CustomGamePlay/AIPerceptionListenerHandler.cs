using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AIPerceptionListenerHandler : IPerceptionListener
{
	public virtual void InitAIPerceptionListener(World world, Entity entity, PerceptionSourceType sourceType = (PerceptionSourceType)14)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return;
		}
		AIPerceptionListenerComponent aIPerceptionListenerComponent = entity.GetComponent<AIPerceptionListenerComponent, Game>();
		if (aIPerceptionListenerComponent == null)
		{
			aIPerceptionListenerComponent = entity.AddComponent<AIPerceptionListenerComponent, Game>(1);
			aIPerceptionListenerComponent.SourceType = sourceType;
			_ = AIUtility.OpenAISensesDebug;
			entity.ModifyComponent<AIPerceptionListenerComponent, Game>(1);
		}
		ResetAIPerceptionInfoContainer(world, entity);
		AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
		if (component == null)
		{
			return;
		}
		MonsterInfoComponent component2 = entity.GetComponent<MonsterInfoComponent>();
		if (component2 != null)
		{
			component.ForgetTargetWhenNoStimulusForTarget = !component2.InstanceInfo.ForgetTargetWhenNoStimulusForTarget;
		}
		component.ProcessStimuliInterval = 1f / 6f;
		component.SensesConfig.Clear();
		for (int i = 1; i <= 4; i++)
		{
			PerceptionSourceType perceptionSourceType = (PerceptionSourceType)(1 << i);
			if (aIPerceptionListenerComponent.SourceType.HasFlag(perceptionSourceType))
			{
				component.SensesConfig.Add(AIPerceptionUtility.GetPerceptionSense(perceptionSourceType));
			}
		}
	}

	public virtual void RemoveAIPerceptionListener(World world, Entity entity)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AIPerceptionListenerComponent component = entity.GetComponent<AIPerceptionListenerComponent, Game>();
			if (component != null)
			{
				component.SourceType = PerceptionSourceType.kSenseNone;
				entity.ModifyComponent<AIPerceptionListenerComponent, Game>(1);
			}
			ResetAIPerceptionInfoContainer(world, entity);
		}
	}

	public virtual void ResetAIPerceptionInfoContainer(World world, Entity entity)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
			if (component != null && component.GameObjectPerceptionInfoContainer.Count > 0)
			{
				CommonObjectPool.Instance().RecycleContainerAllToPool(component.GameObjectPerceptionInfoContainer);
				component.GameObjectPerceptionInfoContainer.Clear();
			}
		}
	}
}
