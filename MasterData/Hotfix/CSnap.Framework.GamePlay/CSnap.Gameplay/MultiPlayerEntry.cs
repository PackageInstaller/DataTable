using CSnap.Core;
using CSnap.Gameplay.Service;
using UnityEngine;

namespace CSnap.Gameplay;

public class MultiPlayerEntry : ClientEntryBase
{
	public MultiPlayerEntry()
	{
		_ = DSConnectionBlackBoard.LaunchLocalDS;
	}

	protected override void OnStart()
	{
		Time.fixedDeltaTime = 1f / 30f;
		m_CurrentMainWorld.GetSingletonComponent<NetworkBridge>().BattleId = DSConnectionBlackBoard.BattleId;
		CommonObjectPool.SetDebugEanbled(value: true);
	}

	public virtual void AddGameModeBeforeBaseModeSystems(SystemGroup systemGroup)
	{
	}

	public virtual void AddGameModeReliableProcessSystems(SystemGroup systemGroup)
	{
	}

	protected override void AddGamePlaySystems(World world, SystemGroup systemGroup)
	{
		base.AddGamePlaySystems(world, systemGroup);
	}

	protected override void AddGamePlayService()
	{
		base.AddGamePlayService();
		ClientLogService clientLogService = new ClientLogService();
		clientLogService.SetAdditionalParams($"{DSConnectionBlackBoard.BattleId}");
		SetupService(clientLogService, tickable: false);
		SetupService(new ClientTimeService(), tickable: false);
	}
}
