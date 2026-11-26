using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用条件节点", 0)]
[Category("世界/通用")]
[Description("通用条件判断分支")]
public class CommConditionNode : FlowNode
{
	private FlowOutput m_Out;

	[Name("条件参数", 0)]
	public BBParameter<List<int>> m_conditionArgsInput;

	[Name("条件默认值", 0)]
	public BBParameter<bool> m_defaultResult = false;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddValueOutput("条件结果", GetConditionOut);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		m_Out.Call(flow);
	}

	private bool GetConditionOut()
	{
		bool result = m_defaultResult.value;
		if (m_conditionArgsInput.value != null && m_conditionArgsInput.value.Count > 0)
		{
			int condId = AzurWorld.ConditionMgr.CreateCond(m_conditionArgsInput.value, null);
			result = AzurWorld.ConditionMgr.CheckCond(condId);
			AzurWorld.ConditionMgr.Free(condId);
		}
		return result;
	}
}
