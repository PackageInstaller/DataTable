using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("判定事件的触发次数与状态", 0)]
[Category("世界/通用/事件")]
[Description("触发增量")]
public class AddEventTriggerCount : WorldFlowNode
{
	private FlowInput m_eventIn;

	private FlowOutput m_success;

	private EntityInput<EntityHandle> m_entity;

	private ValueInput<int> m_startCount;

	private ValueInput<int> m_baseCount;

	private ValueInput<int> m_maxCount;

	private int m_nowCount;

	private int m_endCount;

	private bool m_isInit = true;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		m_eventIn = AddFlowInput("eventIn", OnInputAdd);
		m_success = AddFlowOutput("Success");
		m_startCount = AddValueInput<int>("Start Count");
		m_baseCount = AddValueInput<int>("Add Base");
		m_maxCount = AddValueInput<int>("Max Count");
		AddValueOutput("End Count", () => m_endCount);
	}

	private void OnInputAdd(Flow f)
	{
		if (m_isInit)
		{
			m_isInit = false;
			m_nowCount = m_startCount.value;
		}
		if (m_nowCount <= m_maxCount.value)
		{
			m_nowCount += m_baseCount.value;
			if (m_nowCount > m_maxCount.value)
			{
				m_endCount = m_nowCount;
				m_success.Call(f);
			}
		}
	}
}
