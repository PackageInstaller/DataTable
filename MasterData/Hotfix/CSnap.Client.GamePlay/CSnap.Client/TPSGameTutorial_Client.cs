using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameTutorial_Client : TPSGame_Client
{
	protected override string GameModeTag => "Tutorial";

	protected override void OnInitialize()
	{
		base.OnInitialize();
		SimulateCreateStandaloneMonster();
	}

	private void SimulateCreateRole()
	{
		NetworkedPlayerLifecycleBaseComponent singletonComponent = world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>();
		BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
		{
			PlayerId = DSConnectionBlackBoard.PlayerId,
			GroupId = 0u,
			GroupIndex = 0u
		};
		uint[] array = new uint[3] { 2001001001u, 2001002001u, 2001003001u };
		for (int i = 0; i < 3; i++)
		{
			RoleInfo item = new RoleInfo
			{
				RoleId = array[i],
				Level = 0
			};
			battlePlayerSyncInfo.RoleInfos.Add(item);
		}
		singletonComponent.SpawningStandalonePlayers.Enqueue((PlayerSyncInfo)battlePlayerSyncInfo);
	}

	private void SimulateCreateStandaloneMonster()
	{
		EntitySpawnUtil.SpawnStandaloneMonsterEntity(world, new MonsterSpawnInfo
		{
			SpawnPos = float3.zero,
			MonsterInstanceId = 1,
			isStandaloneMonster = true
		});
	}
}
