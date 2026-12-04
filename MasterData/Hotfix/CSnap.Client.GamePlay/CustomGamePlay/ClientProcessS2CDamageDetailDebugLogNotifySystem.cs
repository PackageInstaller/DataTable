using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessS2CDamageDetailDebugLogNotifySystem : ClientProcessReliableMsgBaseSystem<S2CDamageDetailDebugLogNotify>
{
	protected override bool ProcessSingleReliableMsg(S2CDamageDetailDebugLogNotify _msg)
	{
		return true;
	}
}
