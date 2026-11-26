using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据ID检查地图对象是否完成", 0)]
[Category("世界/通用/大世界")]
[Description("根据ID检查地图对象是否完成")]
public class CheckWorldMapObjectCompleteById : WorldFlowNode
{
	public ValueInput<int> m_ObjectID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private Flow m_Flow;

	private bool m_HaveListen;

	private bool m_IsComplete;

	protected override void RegisterPorts()
	{
		m_ObjectID = AddValueInput<int>("地图对象ID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		AddValueOutput("IsComplete", () => m_IsComplete);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	private void OnFlowInput(Flow f)
	{
		m_IsComplete = CheckWorldMapObjectComplete();
		m_FlowOutput.Call(f);
	}

	private bool CheckWorldMapObjectComplete()
	{
		return AzurWorld.service.map.IsObjectComplete(m_ObjectID.value);
	}
}
