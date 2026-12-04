using CSnap.Client.Flows;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_ClickMask))]
public class LobbyGuide_ClickMask : LobbyGuideStepNodeBase
{
	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool target)
	{
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
		DoOutput("Out");
	}
}
