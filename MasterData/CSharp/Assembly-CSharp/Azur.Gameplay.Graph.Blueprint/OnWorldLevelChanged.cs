using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("当世界等级发生变化", 0)]
[Category("世界/通用")]
[Description("当世界等级发生变化")]
public class OnWorldLevelChanged : WorldEventNode
{
	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnWorldLevelChange, OnComplete);
	}

	protected override void OnStop()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnWorldLevelChange, OnComplete);
	}

	private void OnComplete(EWorldEvent eventId, VarList args)
	{
		m_Out.Call(Flow.New);
	}
}
