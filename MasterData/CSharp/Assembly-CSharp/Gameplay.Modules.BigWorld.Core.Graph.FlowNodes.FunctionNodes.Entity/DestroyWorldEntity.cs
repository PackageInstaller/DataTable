using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Gameplay.Modules.BigWorld.Core.Graph.FlowNodes.FunctionNodes.Entity;

[Name("销毁WorldObject", 0)]
[Category("世界/通用/entity")]
[Description("销毁WorldObject")]
public class DestroyWorldEntity : WorldFlowNode
{
	private ValueInput<int> m_WorldObjId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_WorldObjId = AddValueInput<int>("WorldMapId");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		if (m_WorldObjId != null && m_WorldObjId.value != 0)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_WorldObjId.value, isActive: false);
		}
		m_Out.Call(f);
	}
}
