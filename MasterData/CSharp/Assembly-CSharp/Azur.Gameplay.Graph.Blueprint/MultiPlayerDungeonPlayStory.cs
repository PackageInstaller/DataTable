using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("多人副本播放剧情", 0)]
[Category("世界/多人副本")]
[Description("多人副本播放剧情(导出给服务器用的节点)")]
public class MultiPlayerDungeonPlayStory : WorldFlowNode
{
	public ValueInput<int> m_StoryID;

	public ValueInput<int> m_RelativeWorldMapID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_StoryID = AddValueInput<int>("剧情ID");
		m_RelativeWorldMapID = AddValueInput<int>("相对地图对象ID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
	}
}
