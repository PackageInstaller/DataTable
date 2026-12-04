using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ClientBlipLifeReactiveSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, BlipPropertScouterComponent>.value).AnyOfTags(3).NoneOfTags(4);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(SpawnPlayer);
		monitors += obj.OnRemoved(RemovePlayer);
	}

	protected void SpawnPlayer(List<Entity> entities)
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		foreach (Entity entity in entities)
		{
			service?.DoBroadCast(7000u, entity.ID);
		}
	}

	protected void RemovePlayer(List<Entity> entities)
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		foreach (Entity entity in entities)
		{
			service?.DoBroadCast(7001u, entity.ID);
		}
	}
}
