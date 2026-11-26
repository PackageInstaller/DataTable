using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本交互", 0)]
[Category("世界/多人副本")]
[Description("多人副本交互(导出给服务器用的节点)")]
public class MultiPlayerDungeonWaitInteract : WorldFlowNode
{
	[Name("交互类型", 0)]
	public EMultiPlayerDungeonInteractType m_InteractType;

	public ValueInput<int> m_InteractObjectID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	protected override void RegisterPorts()
	{
		m_InteractObjectID = AddValueInput<int>("交互对象ID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
	}

	private void OnFlowInput(Flow f)
	{
	}
}
