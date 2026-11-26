using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class GetRandomListMultiValue<T> : FlowNode
{
	[Name("表格id交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(1)]
	private int m_outputCount;

	private List<T> m_resultList = new List<T>();

	private ValueInput<List<T>> m_inputList;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("", OnInput);
		m_Output = AddFlowOutput("");
		m_inputList = AddValueInput<List<T>>("List");
		OnInput(Flow.New);
		for (int i = 0; i < m_outputCount; i++)
		{
			int index = i;
			AddValueOutput($"value{i}", () => m_resultList.SafeGetDataSlient(index));
		}
	}

	private void OnInput(Flow f)
	{
		if (m_inputList != null && m_inputList.value != null)
		{
			m_resultList.Clear();
			for (int i = 0; i < m_inputList.value.Count; i++)
			{
				m_resultList.Add(m_inputList.value.get_Item(i));
			}
			int num = m_resultList.Count - m_outputCount;
			for (int j = 0; j < num; j++)
			{
				int index = Random.Range(0, m_resultList.Count);
				m_resultList.RemoveAt(index);
			}
			if (m_Output != null)
			{
				m_Output.Call(f);
			}
		}
	}
}
