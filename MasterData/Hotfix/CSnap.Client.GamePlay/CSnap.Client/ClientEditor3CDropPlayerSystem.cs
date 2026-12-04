#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientEditor3CDropPlayerSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		monitors += GetContext<Singleton>().GetGroup(Matcher.AllOfTags(1)).OnAdded(DropPlayer);
	}

	private void DropPlayer(List<Entity> entities)
	{
		World world = GetWorld();
		if (world != null)
		{
			Log.Publish("[ClientEditor3CDropPlayerSystem]: DropPlayer");
			BattlePlayerSyncInfo standaloneSimulatePlayerInfo = DSConnectionBlackBoard.GetStandaloneSimulatePlayerInfo();
			if (standaloneSimulatePlayerInfo != null)
			{
				DSConnectionBlackBoard.ClearStandaloneSimulatePlayerInfo();
				world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>().SpawningStandalonePlayers.Enqueue((PlayerSyncInfo)standaloneSimulatePlayerInfo);
				PrintSimulatePlayerInfo(standaloneSimulatePlayerInfo);
			}
		}
	}

	private void PrintSimulatePlayerInfo(BattlePlayerSyncInfo _playerInfo)
	{
	}
}
