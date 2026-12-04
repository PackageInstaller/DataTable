#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameModeServerInitWeaponSystem : GameModeBaseWeaponSystem
{
	protected IMatcher m_ServerPawnMatcher;

	protected override void OnCreate()
	{
		if (GetWorld().IsRunningDedicatedServer() || GetWorld().IsStandalone)
		{
			IMatcher matcher = Matcher.AllOfTags(30);
			monitors += GetContext<Game>().GetGroup(matcher).OnAdded(Process);
		}
		else
		{
			Log.Error("GameModeServerInitWeaponSystem Only Runs In IsRunningDedicatedServer or IsStandalone");
		}
	}

	protected override void Process(List<Entity> entities)
	{
		if (!GetWorld().IsRunningDedicatedServer() && !GetWorld().IsStandalone)
		{
			return;
		}
		World world = GetWorld();
		for (int i = 0; i < entities.Count; i++)
		{
			Entity entity = entities[i];
			if (entity.HasTag(30))
			{
				entity.RemoveTag(30);
				ProcessLifeCycle(entity, world);
			}
		}
	}
}
