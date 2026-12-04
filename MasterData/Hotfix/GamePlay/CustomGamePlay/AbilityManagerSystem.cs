using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AbilityManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public AbilityManagerSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public void Initialize()
	{
		GetWorld().GetSingletonComponent<EditorTimelineSingletonComponent>().EditorLogicTimelineDataBases = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetAllAbilityLogicTimeLine();
	}

	public AbilityManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, AbilityComponent>.value);
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			HandleSingleAbilityEntity(world, entities[i]);
		}
	}

	private void HandleSingleAbilityEntity(World world, Entity entity)
	{
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component != null)
		{
			List<IAbilityCore> abilityBases = component.AbilityCompData.AbilityBases;
			for (int i = 0; i < abilityBases.Count; i++)
			{
				abilityBases[i].Execute();
			}
		}
	}
}
