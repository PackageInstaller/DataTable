#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProgressOccupyGmMemberReliableSystem : ClientProcessReliableMsgBaseSystem<S2COccupyGmMemberValueChangeReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2COccupyGmMemberValueChangeReliableMsg notify)
	{
		OccupyGameModeComponent singletonComponent = GetWorld().GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			CSnapLogInstance.Error("[ClientProgressOccupyGmMemberReliableSystem] occupyGameModeComponent is null");
			return false;
		}
		if (notify.TeamId == 0)
		{
			singletonComponent.SetGMMemberCount();
		}
		else
		{
			singletonComponent.SetGMMemberCount(notify.TeamId, notify.Value);
		}
		CSnapLogInstance.Publish($"[ClientProgressOccupyGmMemberReliableSystem] occupyGameModeComponent S2COccupyGmMemberValueChangeReliableMsg: teamId:{notify.TeamId} value:{notify.Value}");
		Signals.Get<OccupyModeGmMemberChangeSignal>().Dispatch(notify.TeamId, notify.Value);
		return true;
	}
}
