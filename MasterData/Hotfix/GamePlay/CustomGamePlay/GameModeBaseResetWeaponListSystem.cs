using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameModeBaseResetWeaponListSystem : GameModeBaseWeaponSystem
{
	protected IMatcher m_ServerPawnMatcher = CommonMatcher.RoleMatcher;

	protected IMatcher m_ClientPawnMatcher = CommonMatcher.LocalRoleMatcher;

	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOfTags(32);
		monitors += GetContext<Game>().GetGroup(matcher).OnAdded(Process);
	}

	protected override void Process(List<Entity> entities)
	{
		World world = GetWorld();
		Entity[] entities2 = m_Context.GetEntities(world.IsRunningDedicatedServer() ? m_ServerPawnMatcher : m_ClientPawnMatcher);
		foreach (Entity entity in entities2)
		{
			if (entity.HasTag(32))
			{
				entity.RemoveTag(32);
				ProcessLifeCycle(entity, world);
			}
		}
	}
}
