using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("事件触发计数组件", 0)]
[Category("世界/通用/事件")]
[Description("触发增量")]
public class IncrementEventCount : WorldFlowNode
{
	private FlowInput m_eventIn;

	private FlowOutput m_success;

	private EntityInput<EntityHandle> m_entity;

	private ValueInput<int> m_changeCount;

	private ValueInput<int> m_baseCount;

	private int m_nowCount;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		m_eventIn = AddFlowInput("eventIn", OnInputAdd);
		m_success = AddFlowOutput("Success");
		m_changeCount = AddValueInput<int>("Change Count");
		m_baseCount = AddValueInput<int>("Add Base");
		AddValueOutput("Export Count", () => m_nowCount);
	}

	private void OnInputAdd(Flow f)
	{
		m_nowCount = m_changeCount.value + m_baseCount.value;
		m_success.Call(f);
	}
}
