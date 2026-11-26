using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据ID删除地图对象", 0)]
[Category("世界/通用/大世界")]
[Description("根据地图对象ID删除地图对象")]
public class RemoveWorldMapObjectById : WorldFlowNode
{
	public ValueInput<int> m_ObjectID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_ObjectID = AddValueInput<int>("地图对象ID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
		AzurWorld.service.map.MarkObjectActiveState(m_ObjectID.value, isActive: false);
		m_FlowOutput.Call(f);
	}
}
