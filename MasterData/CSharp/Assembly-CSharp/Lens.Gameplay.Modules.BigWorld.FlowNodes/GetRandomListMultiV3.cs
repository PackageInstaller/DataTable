using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class GetRandomListMultiV3 : FlowNode
{
	[Name("表格id交互数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(1)]
	private int m_outputCount;

	private List<Vector3> m_resultList = new List<Vector3>();

	private ValueInput<List<Vector3>> m_inputList;

	protected override void RegisterPorts()
	{
		AddFlowInput("", OnInput);
		m_inputList = AddValueInput<List<Vector3>>("List");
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
				m_resultList.RemoveAt(Random.Range(0, m_resultList.Count));
			}
		}
	}
}
