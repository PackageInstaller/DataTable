using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本结束", 0)]
[Category("世界/多人副本")]
[Description("多人副本结束(导出给服务器用的节点)")]
public class MultiPlayerDungeonFinish : WorldFlowNode
{
	private FlowInput m_FlowInput;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
	}
}
