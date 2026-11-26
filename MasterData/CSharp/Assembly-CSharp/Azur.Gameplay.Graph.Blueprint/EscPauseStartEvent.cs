using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("ESC暂停开始事件", 0)]
[Category("世界/通用/事件")]
[Description("监听ESC暂停事件，打开ESC暂停界面时触发")]
public class EscPauseStartEvent : WorldEventNode
{
	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EEscPauseWorld, OnEscPauseWorld);
	}

	protected override void OnStop()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EEscPauseWorld, OnEscPauseWorld);
	}

	private void OnEscPauseWorld(EWorldEvent id, VarList args)
	{
		m_FlowOutput.Call(default);
	}
}
