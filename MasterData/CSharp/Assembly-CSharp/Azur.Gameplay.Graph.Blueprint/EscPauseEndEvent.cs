using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("ESC暂停结束事件", 0)]
[Category("世界/通用/事件")]
[Description("监听ESC暂停事件，ESC暂停界面关闭恢复时触发")]
public class EscPauseEndEvent : WorldEventNode
{
	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EEscResumeWorld, OnEscResumeWorld);
	}

	protected override void OnStop()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EEscResumeWorld, OnEscResumeWorld);
	}

	private void OnEscResumeWorld(EWorldEvent id, VarList args)
	{
		m_FlowOutput.Call(default);
	}
}
