using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessShowDialogReliableSystem : ClientProcessReliableMsgBaseSystem<S2CShowDialogNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(S2CShowDialogNotifyReliable requestMsg)
	{
		if (requestMsg != null)
		{
			Signals.Get<DialogueAddSignal>().Dispatch(requestMsg.dialogGroupId, requestMsg.dialogIndexId);
			return true;
		}
		return false;
	}
}
