using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 存储对象索引列表", 0)]
[Category("世界/玩法")]
[Description("存储对象索引列表")]
public class PlayableSaveIndexes : WorldFlowNode
{
	[Name("存储索引列表", 0)]
	public BBParameter<List<int>> indexesList;

	private ValueInput<List<int>> m_InputIndexes;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_InputIndexes = AddValueInput<List<int>>("Indexes 列表");
	}

	private void OnFlowInput(Flow flow)
	{
		InitList();
		m_FlowOutput.Call(flow);
	}

	private void InitList()
	{
		if (indexesList.value != null)
		{
			indexesList.value.Clear();
			if (m_InputIndexes.value != null && m_InputIndexes.value.Count != 0)
			{
				indexesList.value.AddRange(m_InputIndexes.value);
			}
		}
	}
}
