using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 关联开关解谜", 0)]
[Category("世界/玩法")]
[Description("通用玩法 关联开关解谜")]
public class PuzzleMutualExclusionNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_Complete;

	private ValueInput<int> m_CurIndex;

	private ValueInput<bool> m_CurIndexValue;

	private ValueInput<int> m_NoCompleteEventId;

	[Name("未完成时触发模块", 0)]
	[GatherPortsCallback]
	public PlayableTargetType m_NoCompleteTargetType = PlayableTargetType.PlayableObject;

	private ValueInput<int> m_CompleteEventId;

	[Name("完成时触发模块", 0)]
	[GatherPortsCallback]
	public PlayableTargetType m_CompleteTargetType = PlayableTargetType.PlayableObject;

	[Name("关联开关idList", 0)]
	public BBParameter<List<int>> m_ValueMutualExclusionIdList;

	[Name("关联开关数量", 0)]
	public BBParameter<int> m_ValueMutualExclusionCount;

	[Name("关联开关参数解析Dict", 0)]
	public BBParameter<Dictionary<int, List<int>>> m_MutualExclusionDict;

	[Name("关联开关已激活参数Dict", 0)]
	public BBParameter<Dictionary<string, int>> m_CurCompleteStateDict;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_Complete = AddFlowOutput("条件达成");
		m_CurIndex = AddValueInput<int>("当前对象索引Index");
		m_CurIndexValue = AddValueInput<bool>("当前对象开启&关闭");
		m_NoCompleteEventId = AddValueInput<int>("未完成时触发的事件Id");
		m_CompleteEventId = AddValueInput<int>("完成时触发的事件Id");
	}

	private void OnFlowInput(Flow flow)
	{
		List<int> list = HandleMutualExclusion();
		bool flag = true;
		foreach (KeyValuePair<string, int> item in m_CurCompleteStateDict.value)
		{
			if (item.Value == 0)
			{
				flag = false;
				break;
			}
		}
		if (m_NoCompleteEventId.value > 0 && list != null)
		{
			foreach (int item2 in list)
			{
				PlayableGraphHelper.PlayableTriggerEvent(graphTarget, m_NoCompleteTargetType, m_NoCompleteEventId.value, item2, m_CurCompleteStateDict.value.get_Item(item2.ToString()));
			}
		}
		if (!flag)
		{
			return;
		}
		if (m_CompleteEventId.value > 0)
		{
			if (m_ValueMutualExclusionIdList?.value != null && m_ValueMutualExclusionIdList.value.Count > 0)
			{
				foreach (int item3 in m_ValueMutualExclusionIdList.value)
				{
					PlayableGraphHelper.PlayableTriggerEvent(graphTarget, m_CompleteTargetType, m_CompleteEventId.value, item3);
				}
			}
			else
			{
				for (int i = 0; i < m_ValueMutualExclusionCount.value; i++)
				{
					PlayableGraphHelper.PlayableTriggerEvent(graphTarget, m_CompleteTargetType, m_CompleteEventId.value, i);
				}
			}
		}
		m_Complete.Call(flow);
	}

	private List<int> HandleMutualExclusion()
	{
		int value = m_CurIndex.value;
		m_CurCompleteStateDict.value.set_Item(value.ToString(), m_CurIndexValue.value ? 1 : 0);
		if (m_MutualExclusionDict.value == null || !m_MutualExclusionDict.value.TryGetValue(value, out var value2))
		{
			return null;
		}
		foreach (int item in value2)
		{
			m_CurCompleteStateDict.value.set_Item(item.ToString(), (m_CurCompleteStateDict.value.get_Item(item.ToString()) != 1) ? 1 : 0);
		}
		return value2;
	}
}
