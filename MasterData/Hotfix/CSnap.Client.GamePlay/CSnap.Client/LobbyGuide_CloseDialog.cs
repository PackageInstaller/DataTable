using CSnap.Client.Flows;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Action_CloseDialog))]
public class LobbyGuide_CloseDialog : LobbyGuideNodeBase
{
	protected override void OnStart()
	{
		base.OnStart();
		Signals.Get<FlowDialogCloseListenSignal>().Dispatch();
		DoOutput("Out");
	}
}
