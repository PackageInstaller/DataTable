using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ServerBlipLifeReactiveSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, PlayerPropertyAvartarComponent>.value).AnyOfTags(3).NoneOfTags(4, 35);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(SpawnPlayer);
		monitors += obj.OnRemoved(RemovePlayer);
	}

	protected void SpawnPlayer(List<Entity> entities)
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		if (service == null)
		{
			return;
		}
		foreach (Entity entity in entities)
		{
			service.DoBroadCast(7000u, entity.ID);
		}
		service.DoBroadCast(3002u, entities.Count);
	}

	protected void RemovePlayer(List<Entity> entities)
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		if (service == null)
		{
			return;
		}
		foreach (Entity entity in entities)
		{
			service.DoBroadCast(7001u, entity.ID);
		}
		service.DoBroadCast(3002u, -entities.Count);
	}
}
