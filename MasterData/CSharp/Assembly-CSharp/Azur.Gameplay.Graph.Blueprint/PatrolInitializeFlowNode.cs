using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("巡逻数据初始化", 0)]
[Category("世界/通用/entity")]
[Description("巡逻数据初始化")]
public class PatrolInitializeFlowNode : WorldFlowNode
{
	[Name("路径ID", 0)]
	public BBParameter<int> m_PathId;

	[BlackboardOnly]
	[Name("路径点列表 (Out)", 0)]
	public BBParameter<List<Vector3>> m_PathPosList;

	[Name("路径点起始索引", 0)]
	public BBParameter<int> m_PathPosNo;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> m_IsPatrolEnd;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始", OnExecute);
		m_FlowOutput = AddFlowOutput("成功");
	}

	protected void OnExecute(Flow flow)
	{
		TDWorldPathNode data = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(m_PathId.value);
		if (data == null)
		{
			MJLog.LogError("在 TDWorldPathNodeTable 中未找到 id = {0}", m_PathId.value);
		}
		else
		{
			IReadOnlyList<Vector3> pathNodeVector = data.GetPathNodeVector();
			if (pathNodeVector.Count == 0)
			{
				MJLog.LogError("路径为空 id = {0}", m_PathId.value);
			}
			if (m_PathPosList.value == null)
			{
				m_PathPosList.value = new List<Vector3>();
			}
			m_PathPosList.value.Clear();
			m_PathPosList.value.AddRange(pathNodeVector);
		}
		m_PathPosNo.value = -1;
		m_IsPatrolEnd.value = false;
		m_FlowOutput.Call(flow);
	}
}
