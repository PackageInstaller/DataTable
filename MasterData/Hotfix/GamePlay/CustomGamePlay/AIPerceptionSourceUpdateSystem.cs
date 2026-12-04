#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AIPerceptionSourceUpdateSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem
{
	private AIPerceptionSingletonComponent GlobalPerceptionComp;

	protected override void OnCreate()
	{
		IGroup obj = GetContext<Game>().GetGroup(Matcher<Game>.AllOf<AIPerceptionSourceComponent>());
		monitors += obj.OnModified(OnUpdatePerceptionSource);
		GlobalPerceptionComp = GetWorld().GetSingletonComponent<AIPerceptionSingletonComponent>();
	}

	public void Initialize()
	{
	}

	private void OnUpdatePerceptionSource(List<Entity> entities)
	{
		World world = GetWorld();
		foreach (Entity entity in entities)
		{
			AIPerceptionSourceComponent component = entity.GetComponent<AIPerceptionSourceComponent, Game>();
			if (component != null)
			{
				if (component.SourceType == PerceptionSourceType.kSenseNone)
				{
					RemovePerceptionSource(world, entity);
				}
				else
				{
					AddPerceptionSource(world, entity, component);
				}
			}
			else
			{
				RemovePerceptionSource(world, entity);
			}
		}
	}

	private void AddPerceptionSource(World world, Entity sourceEntity, AIPerceptionSourceComponent sourceComp)
	{
		if (GlobalPerceptionComp.Senses.Count <= 0)
		{
			AIPerceptionUtility.InitAIPerceptionSenses(GetWorld());
			Log.Warning("[AISenses] AIPerceptionSystem还没有实例化感官，便被调用RegisterSource了，注意调用时机！");
		}
		PerceptionSourceType sourceType = sourceComp.SourceType;
		GlobalPerceptionComp.AllSources[sourceEntity.ID] = sourceType;
		_ = AIUtility.OpenAISensesDebug;
		foreach (PerceptionSourceType key in GlobalPerceptionComp.Senses.Keys)
		{
			if (sourceType.HasFlag(key))
			{
				GlobalPerceptionComp.Senses[key].RegisterSource(sourceEntity.ID);
			}
		}
	}

	private void RemovePerceptionSource(World world, Entity sourceEntity)
	{
		if (!GlobalPerceptionComp.AllSources.TryGetValue(sourceEntity.ID, out var value))
		{
			Log.Error($"[AISenses] RemovePerceptionSource UnregisterSource Error。 Entity id:{sourceEntity.ID}");
			return;
		}
		_ = AIUtility.OpenAISensesDebug;
		foreach (PerceptionSourceType key in GlobalPerceptionComp.Senses.Keys)
		{
			if (value.HasFlag(key))
			{
				GlobalPerceptionComp.Senses[key].UnregisterSource(sourceEntity.ID);
			}
		}
		GlobalPerceptionComp.AllSources.Remove(sourceEntity.ID);
	}
}
