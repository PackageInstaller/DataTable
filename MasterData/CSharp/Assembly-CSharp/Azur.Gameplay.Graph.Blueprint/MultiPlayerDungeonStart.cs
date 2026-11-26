using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本开始", 0)]
[Category("世界/多人副本")]
[Description("多人副本开始(导出给服务器用的节点)")]
public class MultiPlayerDungeonStart : WorldEventNode
{
	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
	}
}
