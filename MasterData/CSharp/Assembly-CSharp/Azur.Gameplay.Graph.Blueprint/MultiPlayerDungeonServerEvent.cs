using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本事件", 0)]
[Category("世界/多人副本")]
[Description("多人副本事件(导出给服务器用的节点)")]
public class MultiPlayerDungeonServerEvent : WorldEventNode
{
	[Name("事件类型", 0)]
	public EMultiPlayerDungeonServerEventType m_EventType;

	public ValueInput<int> m_NpcID;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_NpcID = AddValueInput<int>("NpcID");
		m_FlowOutput = AddFlowOutput("Out");
	}
}
