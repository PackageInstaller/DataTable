using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

public class PlayableSendUIEvent : WorldFlowNode
{
	private ValueInput<EPlayable2UIEvent> m_WorldEvent;

	protected override void RegisterPorts()
	{
		m_WorldEvent = AddValueInput<EPlayable2UIEvent>("UI Event");
		FlowOutput o = AddFlowOutput("out");
		AddFlowInput("In", (Flow f) =>
		{
			EventAdapter<EPlayable2UIEvent>.instance.Dispatch(EPlayable2UIEvent.PlayCommonEffect);
			o.Call(f);
		});
	}
}
