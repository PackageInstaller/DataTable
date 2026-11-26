using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Name("解谜状态检查", 0)]
[Category("世界/解谜")]
[Description("解谜状态检查")]
public class PuzzleCheckStateNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private List<FlowOutput> m_StateOutputs = new List<FlowOutput>();

	private FlowOutput m_UnCompleteOutput;

	private FlowOutput m_CompleteOutput;

	public List<EWorldObjectStateType> m_StateTypes = new List<EWorldObjectStateType>();

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		for (int i = 0; i < m_StateTypes.Count; i++)
		{
			m_StateOutputs.Add(AddFlowOutput($"State {m_StateTypes.get_Item(i)}"));
		}
		m_CompleteOutput = AddFlowOutput("已完成");
		m_UnCompleteOutput = AddFlowOutput("未完成");
	}

	private void OnFlowInput(Flow flow)
	{
		int graphContinerState = GraphHelper.GetGraphContinerState(entity, graphTarget);
		if (m_StateTypes.Contains((EWorldObjectStateType)graphContinerState))
		{
			int index = m_StateTypes.IndexOf((EWorldObjectStateType)graphContinerState);
			m_StateOutputs.get_Item(index).Call(flow);
		}
		if (GraphHelper.GetGraphContinerComplate(entity, graphTarget))
		{
			m_CompleteOutput.Call(flow);
		}
		else
		{
			m_UnCompleteOutput.Call(flow);
		}
	}
}
