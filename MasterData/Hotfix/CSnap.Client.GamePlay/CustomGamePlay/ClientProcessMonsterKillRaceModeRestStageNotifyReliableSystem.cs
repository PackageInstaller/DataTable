using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessMonsterKillRaceModeRestStageNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<S2CMonsterKillRaceModeRestStageReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CMonsterKillRaceModeRestStageReliableMsg _msg)
	{
		Signals.Get<PVEMonsterKillRaceEnterRestSignal>().Dispatch(_msg.CurrentUseTime, _msg.TotalTime, _msg.FinishTime, _msg.RestTimeInterval);
		return true;
	}
}
