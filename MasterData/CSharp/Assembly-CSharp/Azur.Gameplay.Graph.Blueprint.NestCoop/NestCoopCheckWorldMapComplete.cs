using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.NestCoop;

[Name("巢穴检测对象状态", 0)]
[Category("世界/巢穴")]
[Description("巢穴检测对象状态")]
public class NestCoopCheckWorldMapComplete : WorldFlowNode
{
	public ValueInput<int> m_WorldMapID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	protected override void RegisterPorts()
	{
		m_WorldMapID = AddValueInput<int>("检测对象");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
	}

	private void OnFlowInput(Flow f)
	{
	}
}
