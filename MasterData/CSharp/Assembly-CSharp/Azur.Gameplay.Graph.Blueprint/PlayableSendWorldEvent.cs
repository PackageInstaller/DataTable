using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 发送 World Event 事件", 0)]
[Category("世界/玩法")]
[Description("通用玩法，发送 World Event")]
public class PlayableSendWorldEvent : WorldFlowNode
{
	private ValueInput<EWorldEvent> m_WorldEvent;

	private ValueInput<int> m_IntParam;

	protected override void RegisterPorts()
	{
		m_WorldEvent = AddValueInput<EWorldEvent>("World Event");
		m_IntParam = AddValueInput<int>("Int Param");
		FlowOutput o = AddFlowOutput("out");
		AddFlowInput("In", (Flow f) =>
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(m_WorldEvent.value, VarList.Get() < m_IntParam.value);
			o.Call(f);
		});
	}
}
