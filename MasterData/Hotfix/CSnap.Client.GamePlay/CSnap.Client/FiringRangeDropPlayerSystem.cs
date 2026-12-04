using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class FiringRangeDropPlayerSystem : ReactiveSystemBase<Game>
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
			Tables tables = GameConfigManager.GetTables(world);
			SceneGameModeConfig sceneGameModeConfig = tables.TbGameModesConfig.Get((int)DSConnectionBlackBoard.GameMapId);
			PlayerRoleCreateConfig playerRoleCreateConfig = tables.TbPlayerRoleCreateConfig.Get(sceneGameModeConfig.RoleConfig);
			BattlePlayerSyncInfo standaloneSimulatePlayerInfo = DSConnectionBlackBoard.GetStandaloneSimulatePlayerInfo();
			DSConnectionBlackBoard.ClearStandaloneSimulatePlayerInfo();
			standaloneSimulatePlayerInfo.StandaloneSpawnPos = new float3(playerRoleCreateConfig.SpawnPosition.X, playerRoleCreateConfig.SpawnPosition.Y, playerRoleCreateConfig.SpawnPosition.Z);
			standaloneSimulatePlayerInfo.StandaloneSpawnRot = new float3(playerRoleCreateConfig.SpawnRotation.X, playerRoleCreateConfig.SpawnRotation.Y, playerRoleCreateConfig.SpawnRotation.Z);
			world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>().SpawningStandalonePlayers.Enqueue((PlayerSyncInfo)standaloneSimulatePlayerInfo);
			PrintSimulatePlayerInfo(standaloneSimulatePlayerInfo);
		}
	}

	private void PrintSimulatePlayerInfo(BattlePlayerSyncInfo _playerInfo)
	{
	}
}
