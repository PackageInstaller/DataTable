using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessMonsterKillRaceModeBattleStageNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<S2CMonsterKillRaceModeBattleStageReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CMonsterKillRaceModeBattleStageReliableMsg _msg)
	{
		Signals.Get<PVEMonsterKillRaceEnterBattleSignal>().Dispatch(_msg.CurrentRound, _msg.LevelMissionId, _msg.StartTime, _msg.FinishTime);
		return true;
	}
}
