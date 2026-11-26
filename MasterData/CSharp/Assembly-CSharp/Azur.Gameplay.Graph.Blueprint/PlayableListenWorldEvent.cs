using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 监听 World Event 事件", 0)]
[Category("世界/玩法")]
[Description("通用玩法，监听 World Event")]
public class PlayableListenWorldEvent : WorldFlowNode
{
	private ValueInput<EWorldEvent> m_WorldEvent;

	private Flow m_Flow;

	private FlowOutput m_OnCall;

	private int m_INT0;

	protected override void RegisterPorts()
	{
		m_WorldEvent = AddValueInput<EWorldEvent>("World Event");
		AddFlowInput("in", (Flow f) =>
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(m_WorldEvent.value, OnCall);
			EventAdapter<EWorldEvent>.instance.Listen(m_WorldEvent.value, OnCall);
			m_Flow = f;
		});
		m_OnCall = AddFlowOutput("事件触发");
		AddValueOutput("int0", () => m_INT0);
	}

	private void OnCall(EWorldEvent id, VarList args)
	{
		if (id == m_WorldEvent.value)
		{
			if (args != null)
			{
				m_INT0 = args.GetInt(0);
			}
			m_OnCall.Call(m_Flow);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(m_WorldEvent.value, OnCall);
	}
}
