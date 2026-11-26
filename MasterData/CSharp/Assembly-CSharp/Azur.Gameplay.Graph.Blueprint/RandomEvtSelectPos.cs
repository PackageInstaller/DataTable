using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取玩法里位置点", 0)]
[Category("世界/随机事件")]
[Description("根据策划配置的数量，从玩法asset文件里获取位置点")]
public class RandomEvtSelectPos : WorldEventNode
{
	[Name("位置点数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	private int m_needCount;

	private FlowOutput m_sucOutput;

	private FlowOutput m_failOutput;

	private IReadOnlyList<Vector3> m_srcPosList;

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnFlowInput);
		for (int i = 0; i < m_needCount; i++)
		{
			int index = i;
			AddValueOutput($"value{i}", () => GetPos(index));
		}
	}

	private Vector3 GetPos(int index)
	{
		if (m_srcPosList == null)
		{
			MJLog.LogError("RandomEvtSelectPos:m_srcPosList not init");
			return Vector3.zero;
		}
		return m_srcPosList.SafeGetData(index + 1);
	}

	private void OnFlowInput(Flow f)
	{
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		m_srcPosList = AzurWorld.RandomEvtMgr.GetPosList(blackBoardValue);
	}
}
