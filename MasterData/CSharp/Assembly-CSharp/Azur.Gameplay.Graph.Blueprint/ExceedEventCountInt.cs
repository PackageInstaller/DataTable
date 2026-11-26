using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Switch选择值条件(int)", 0)]
[Category("世界/通用")]
[Description("判断完成条件，进行不同选择的输出")]
public class ExceedEventCountInt : WorldFlowNode
{
	private FlowInput m_eventIn;

	private FlowInput m_nodeReset;

	[Name("判断入口与出口数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(1)]
	private int triggerCount = 1;

	private List<FlowOutput> m_success = new List<FlowOutput>();

	private FlowOutput m_either;

	private FlowOutput m_default;

	private List<ValueInput<int>> m_condition = new List<ValueInput<int>>();

	private ValueInput<int> m_exeCount;

	protected override void RegisterPorts()
	{
		m_eventIn = AddFlowInput("eventIn", OnInputAdd);
		m_nodeReset = AddFlowInput("Reset", OnNodeReset);
		m_exeCount = AddValueInput<int>("Execute Count");
		for (int i = 0; i < triggerCount; i++)
		{
			m_condition.Add(AddValueInput<int>($"Condition {i}"));
		}
		for (int j = 0; j < triggerCount; j++)
		{
			m_success.Add(AddFlowOutput($"Exceed {j}"));
		}
		m_either = AddFlowOutput("Either True Append");
		m_default = AddFlowOutput("Default Condition");
	}

	private void OnNodeReset(Flow f)
	{
	}

	private void OnInputAdd(Flow f)
	{
		for (int i = 0; i < m_condition.Count; i++)
		{
			if (m_condition.SafeGetData(i).value == m_exeCount.value)
			{
				m_success.get_Item(i).Call(f);
				m_either.Call(f);
			}
		}
		m_default.Call(f);
	}
}
