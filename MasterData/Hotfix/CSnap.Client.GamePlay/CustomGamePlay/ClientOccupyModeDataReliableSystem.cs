using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientOccupyModeDataReliableSystem : ClientProcessReliableMsgBaseSystem<OccupyModeDataReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(OccupyModeDataReliableMsg _msg)
	{
		Signals.Get<OccupyModeReliableDataSignal>().Dispatch(_msg);
		return true;
	}
}
