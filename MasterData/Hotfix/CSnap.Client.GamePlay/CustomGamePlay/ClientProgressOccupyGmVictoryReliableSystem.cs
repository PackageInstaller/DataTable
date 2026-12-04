#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProgressOccupyGmVictoryReliableSystem : ClientProcessReliableMsgBaseSystem<S2COccupyGmVictoryValueChangeReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2COccupyGmVictoryValueChangeReliableMsg notify)
	{
		OccupyGameModeComponent singletonComponent = GetWorld().GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			CSnapLogInstance.Error("[ClientProgressOccupyGmVictoryReliableSystem] occupyGameModeComponent is null");
			return false;
		}
		if (notify.TeamId == 0)
		{
			singletonComponent.SetGMVictoryValue();
		}
		else
		{
			singletonComponent.SetGMVictoryValue(notify.TeamId, notify.Value);
		}
		CSnapLogInstance.Publish($"[ClientProgressOccupyGmVictoryReliableSystem] occupyGameModeComponent S2COccupyGmMemberValueChangeReliableMsg: teamId:{notify.TeamId} value:{notify.Value}");
		Signals.Get<OccupyModeGmVictoryChangeSignal>().Dispatch(notify.TeamId, notify.Value);
		return true;
	}
}
