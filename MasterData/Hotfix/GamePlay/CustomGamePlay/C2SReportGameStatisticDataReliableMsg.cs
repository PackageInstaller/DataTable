using CSnap.Core;

namespace CustomGamePlay;

public class C2SReportGameStatisticDataReliableMsg : BaseReliableMsg
{
	public uint PlayerID;

	public uint ConnectId;

	public client_event_disconnect EventDisconnect;

	public override void OnReset()
	{
	}
}
