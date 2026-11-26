using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.NestCoop;

[Name("巢穴开始", 0)]
[Category("世界/巢穴")]
[Description("巢穴开始(导出给服务器用的节点)")]
public class NestCoopStart : WorldEventNode
{
	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
	}
}
