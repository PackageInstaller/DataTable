using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class MonsterLifetimeSystem : ExecuteSystemBase<Game>
{
	public MonsterLifetimeSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, MonsterLifetimeComponent>.value);
	}

	public override void Execute()
	{
		base.Execute();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		if (entities.Length != 0)
		{
			Entity[] array = entities;
			foreach (Entity entity in array)
			{
				HandleSingleMonster(entity);
			}
		}
	}

	private void HandleSingleMonster(Entity entity)
	{
		if (entity.HasTag(17))
		{
			return;
		}
		MonsterLifetimeComponent component = entity.GetComponent<MonsterLifetimeComponent>();
		if (component != null)
		{
			World world = GetWorld();
			component.LifeTime -= world.CurrentFrameCommandFrameInterval;
			if (component.LifeTime <= 0f)
			{
				entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.KillActorImmediately(EntityDeathType.NormalKill);
			}
		}
	}
}
