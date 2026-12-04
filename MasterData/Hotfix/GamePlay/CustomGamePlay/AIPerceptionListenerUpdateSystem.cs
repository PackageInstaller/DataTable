using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AIPerceptionListenerUpdateSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem
{
	private AIPerceptionSingletonComponent GlobalPerceptionComp;

	protected override void OnCreate()
	{
		IGroup obj = GetContext<Game>().GetGroup(Matcher<Game>.AllOf<AIPerceptionListenerComponent>());
		monitors += obj.OnModified(OnUpdatePerceptionListener);
		GlobalPerceptionComp = GetWorld().GetSingletonComponent<AIPerceptionSingletonComponent>();
	}

	public void Initialize()
	{
		AIPerceptionUtility.InitAIPerceptionSenses(GetWorld());
	}

	private void OnUpdatePerceptionListener(List<Entity> entities)
	{
		foreach (Entity entity in entities)
		{
			AIPerceptionListenerComponent component = entity.GetComponent<AIPerceptionListenerComponent, Game>();
			if (component != null)
			{
				_ = AIUtility.OpenAISensesDebug;
				if (component.SourceType == PerceptionSourceType.kSenseNone)
				{
					RemovePerceptionListenerEntity(entity);
				}
				else
				{
					AddPerceptionListenerEntity(entity);
				}
			}
			else
			{
				RemovePerceptionListenerEntity(entity);
			}
		}
	}

	private void AddPerceptionListenerEntity(Entity entity)
	{
		AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
		AIPerceptionUtility.UpdateAllSenseConfig(GetWorld(), entity, component);
		AddPerceptionListener(entity, component);
	}

	private void AddPerceptionListener(Entity entity, AIPerceptionComponent inPerceptionComponent)
	{
		World world = GetWorld();
		AIPerceptionListenerComponent component = entity.GetComponent<AIPerceptionListenerComponent, Game>();
		GlobalPerceptionComp.ListenerContainer[entity.ID] = component.SourceType;
		inPerceptionComponent.TeamId = TeamUtils.GetGenericTeamId(world, entity.ID);
		_ = AIUtility.OpenAISensesDebug;
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in GlobalPerceptionComp.Senses)
		{
			if (component.SourceType.HasFlag(sense.Key))
			{
				sense.Value.OnListenerAdded(entity.ID);
				_ = AIUtility.OpenAISensesDebug;
			}
		}
	}

	private void RemovePerceptionListenerEntity(Entity entity)
	{
		RemoveAIPerceptionComponentListener(entity.ID);
	}

	public void RemoveAIPerceptionComponentListener(uint listenerEntityId)
	{
		if (GlobalPerceptionComp.ListenerContainer.TryGetValue(listenerEntityId, out var value))
		{
			RemovedListenerFromSense(listenerEntityId, value);
			GlobalPerceptionComp.ListenerContainer.Remove(listenerEntityId);
		}
	}

	public void RemovedListenerFromSense(uint listenerEntityId, PerceptionSourceType sourceType)
	{
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in GlobalPerceptionComp.Senses)
		{
			if (sourceType.HasFlag(sense.Key))
			{
				sense.Value.OnListenerRemoved(listenerEntityId);
				AISense value = sense.Value;
				if (value != null && value.UpdateOnlyOnPerceptionValueChange)
				{
					sense.Value.OnListenerForgetAll(listenerEntityId);
				}
			}
		}
	}
}
