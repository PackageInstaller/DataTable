using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("监听worldEvent OnModuleTransformationSystemSkillOpen", 0)]
[Category("世界/通用/事件")]
[Description("监听worldEvent OnModuleTransformationSystemSkillOpen")]
public class AddListenWorldEvent : WorldFlowNode
{
	private FlowInput m_eventIn;

	private FlowOutput m_EnterStateOutput;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		m_eventIn = AddFlowInput("in", OnInputAdd);
		m_EnterStateOutput = AddFlowOutput("监听到事件触发后");
	}

	private void OnInputAdd(Flow f)
	{
		m_flow = f;
		AddListener();
	}

	protected override void OnStop()
	{
		RemoveListener();
	}

	private void AddListener()
	{
		RemoveListener();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnModuleTransformationSystemSkillOpen, OnModuleTransformationSystemSkillOpen);
	}

	private void RemoveListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnModuleTransformationSystemSkillOpen, OnModuleTransformationSystemSkillOpen);
	}

	private void OnModuleTransformationSystemSkillOpen(EWorldEvent id, VarList args)
	{
		RemoveListener();
		m_EnterStateOutput.Call(m_flow);
	}
}
