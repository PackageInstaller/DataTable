using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取路径中的下一个点", 0)]
[Category("世界/通用/entity")]
[Description("获取路径中的下一个点")]
public class PatrolNextPathIndexFlowNode : WorldFlowNode
{
	[Name("巡逻类型", 0)]
	[Tooltip("-1: 直接设置 0: 线性循环 1: 往返循环 2: 随机 3: 线性单次")]
	public BBParameter<int> m_PatrolType;

	[BlackboardOnly]
	[Name("路径点列表", 0)]
	public BBParameter<List<Vector3>> m_PathPosList;

	[Name("当前路径索引", 0)]
	public BBParameter<int> m_PathPosNo;

	[BlackboardOnly]
	[Name("下一个路径点", 0)]
	public BBParameter<Vector3> m_PatrolPosition;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> m_IsPatrolEnd;

	private FlowOutput m_SuccessFlowOutput;

	private FlowOutput m_FinishFlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始", OnExecute);
		m_SuccessFlowOutput = AddFlowOutput("找点成功");
		m_FinishFlowOutput = AddFlowOutput("巡逻结束");
	}

	protected void OnExecute(Flow flow)
	{
		if (m_IsPatrolEnd.value)
		{
			m_FinishFlowOutput.Call(flow);
			return;
		}
		int value = m_PathPosNo.value;
		List<Vector3> value2 = m_PathPosList.value;
		int count = value2.Count;
		if (count == 0)
		{
			m_IsPatrolEnd.value = true;
			m_FinishFlowOutput.Call(flow);
			return;
		}
		value++;
		if (value >= count)
		{
			m_IsPatrolEnd.value = true;
			m_FinishFlowOutput.Call(flow);
		}
		else
		{
			m_PathPosNo.value = value;
			m_PatrolPosition.value = value2.get_Item(value);
			m_SuccessFlowOutput.Call(flow);
		}
	}
}
