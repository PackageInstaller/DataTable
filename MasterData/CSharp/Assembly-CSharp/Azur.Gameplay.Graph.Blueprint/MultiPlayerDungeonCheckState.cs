using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本检查副本状态", 0)]
[Category("世界/多人副本")]
[Description("多人副本检查副本状态(导出给服务器用的节点)")]
public class MultiPlayerDungeonCheckState : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowNoPassed;

	private FlowOutput m_FlowHavePassed;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowNoPassed = AddFlowOutput("未通关过");
		m_FlowHavePassed = AddFlowOutput("已通关过");
	}

	private void OnFlowInput(Flow f)
	{
	}
}
