using CSnap.Core;
using CSnap.Gameplay.Service;
using UnityEngine;

namespace CSnap.Gameplay;

public class SingleWorldStandaloneEntry : ClientEntryBase
{
	public SingleWorldStandaloneEntry(EGameNetMode mode = EGameNetMode.NM_Client, EWorldPlayMode playmode = EWorldPlayMode.StandAlonePlay)
		: base(mode, playmode)
	{
	}

	protected override void OnStart()
	{
		Time.fixedDeltaTime = 1f / 30f;
		m_CurrentMainWorld.GetSingletonComponent<NetworkBridge>().BattleId = DSConnectionBlackBoard.BattleId;
	}

	protected override void AddGamePlaySystems(World world, SystemGroup systemGroup)
	{
		base.AddGamePlaySystems(world, systemGroup);
	}

	protected override void AddGamePlayService()
	{
		ClientLogService clientLogService = new ClientLogService();
		clientLogService.SetAdditionalParams($"{DSConnectionBlackBoard.BattleId}");
		SetupService(clientLogService, tickable: false);
		SetupService(new ClientTimeService(), tickable: false);
	}
}
