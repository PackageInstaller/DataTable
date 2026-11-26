using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本传送", 0)]
[Category("世界/多人副本")]
[Description("多人副本传送(导出给服务器用的节点)")]
public class MultiPlayerDungeonTransfer : WorldFlowNode
{
	public ValueInput<int> m_BornPosID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_BornPosID = AddValueInput<int>("BornPosID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
	}
}
