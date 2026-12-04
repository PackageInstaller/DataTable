using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientPVEMonsterKillRaceModeSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	public void EnterState()
	{
		Signals.Get<ReconnectBattleSignal>().AddListener(ReconnectSuccess);
		Signals.Get<PVEMonsterKillRaceEnterBattleSignal>().AddListener(OnEnterBattleSignal);
		Signals.Get<PVEMonsterKillRaceEnterRestSignal>().AddListener(OnEnterRestSignal);
	}

	public void LeaveState()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(ReconnectSuccess);
		Signals.Get<PVEMonsterKillRaceEnterBattleSignal>().RemoveListener(OnEnterBattleSignal);
		Signals.Get<PVEMonsterKillRaceEnterRestSignal>().RemoveListener(OnEnterRestSignal);
	}

	public void Execute()
	{
	}

	private void ReconnectSuccess(bool success)
	{
	}

	private void OnEnterBattleSignal(int currentRoundIndex, long levelMissionId, float battleStartTime, float finishTime)
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<MonsterKillingRaceModeComponent>(createNew: false).CurrentRound = currentRoundIndex;
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BattleWarmUpTimePanelController");
	}

	private void OnEnterRestSignal(float currentUseTime, float totalTime, float finishTime, float restIntervalTime)
	{
		if (!Mathf.Approximately(finishTime, -1f))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleWarmUpTimePanelController", new BattleWarmUpTimeParameterData(finishTime, restIntervalTime));
		}
	}
}
