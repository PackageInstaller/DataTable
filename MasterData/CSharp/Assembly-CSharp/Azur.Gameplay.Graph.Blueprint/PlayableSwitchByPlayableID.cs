using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("通用玩法 按玩法ID分支", 0)]
[Category("世界/玩法")]
[Description("根据当前蓝图所在玩法ID，自动选择对应出口；未匹配时走Default出口")]
[HasRefreshButton]
public class PlayableSwitchByPlayableID : BasePlayableFlowNode
{
	[Name("玩法ID数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	public int playableIdCount;

	[Name("玩法ID列表", 0)]
	[SerializeField]
	[ExposeField]
	public List<int> playableIds = new List<int>();

	private FlowOutput m_DefaultOut;

	private readonly List<FlowOutput> m_CaseOutputs = new List<FlowOutput>();

	private readonly List<int> m_CasePlayableIds = new List<int>();

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_DefaultOut = AddFlowOutput("Default");
		m_CaseOutputs.Clear();
		m_CasePlayableIds.Clear();
		EnsurePlayableIdListSize();
		for (int i = 0; i < playableIdCount; i++)
		{
			int num = playableIds.get_Item(i);
			m_CasePlayableIds.Add(num);
			m_CaseOutputs.Add(AddFlowOutput($"玩法{num}"));
		}
		AddValueOutput("当前玩法ID", GetCurrentPlayableId);
	}

	private void OnFlowInput(Flow flow)
	{
		int currentPlayableId = GetCurrentPlayableId();
		for (int i = 0; i < m_CasePlayableIds.Count; i++)
		{
			if (m_CasePlayableIds.get_Item(i) == currentPlayableId)
			{
				m_CaseOutputs.get_Item(i)?.Call(flow);
				return;
			}
		}
		_ = 0;
		m_DefaultOut?.Call(flow);
	}

	private int GetCurrentPlayableId()
	{
		return Playable?.id ?? 0;
	}

	private void EnsurePlayableIdListSize()
	{
		if (playableIds == null)
		{
			playableIds = new List<int>();
		}
		while (playableIds.Count < playableIdCount)
		{
			playableIds.Add(0);
		}
		while (playableIds.Count > playableIdCount)
		{
			playableIds.RemoveAt(playableIds.Count - 1);
		}
	}
}
