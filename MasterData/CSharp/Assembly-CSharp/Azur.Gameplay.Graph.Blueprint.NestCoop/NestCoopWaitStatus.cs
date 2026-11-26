using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.NestCoop;

[Name("巢穴等待", 0)]
[Category("世界/巢穴")]
[Description("巢穴等待(导出给服务器用的节点)")]
public class NestCoopWaitStatus : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailedOutput;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailedOutput = AddFlowOutput("Failed");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
	}
}
