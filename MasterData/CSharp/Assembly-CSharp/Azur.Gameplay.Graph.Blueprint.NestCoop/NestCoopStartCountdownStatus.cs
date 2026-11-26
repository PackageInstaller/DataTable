using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.NestCoop;

[Name("巢穴开始阶段", 0)]
[Category("世界/巢穴")]
[Description("巢穴开始阶段(导出给服务器用的节点)")]
public class NestCoopStartCountdownStatus : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		m_Output = AddFlowOutput("Out");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
	}
}
