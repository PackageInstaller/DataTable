#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class ClientAfterPOISwitchSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		monitors += GetContext<Singleton>().GetGroup(Matcher.AllOfTags(11)).OnRemoved(OnPOISwitchAfter);
	}

	private void OnPOISwitchAfter(List<Entity> entities)
	{
		World world = GetWorld();
		if (world == null || world.WorldState != EWorldState.Running)
		{
			Log.Error($"[Error]:OnPOISwitchAfter return by world  is null = {world == null} || WorldState = {world?.WorldState}");
			return;
		}
		PawnUtil.RoleSwitchPOIOver(world);
		RestartCPURasterBeforeSwitchPOI();
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(5504u);
	}

	private void RestartCPURasterBeforeSwitchPOI()
	{
	}
}
