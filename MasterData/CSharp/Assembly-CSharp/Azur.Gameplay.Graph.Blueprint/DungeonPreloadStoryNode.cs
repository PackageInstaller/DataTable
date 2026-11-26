using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本预加载剧情", 0)]
[Category("世界/副本")]
[Description("预加载副本流程后续需要播放的剧情，加载完成后继续执行流程")]
public class DungeonPreloadStoryNode : WorldFlowNode
{
	private ValueInput<List<int>> m_StoryIds;

	private FlowOutput m_Out;

	private Flow m_PendingFlow;

	private bool m_IsPreloading;

	protected override void RegisterPorts()
	{
		m_StoryIds = AddValueInput<List<int>>("剧情Id列表");
		AddFlowInput("开始预加载", OnFlowInput);
		m_Out = AddFlowOutput("预加载完成");
	}

	protected override void OnStop()
	{
		m_IsPreloading = false;
		m_PendingFlow = default;
	}

	private void OnFlowInput(Flow flow)
	{
		if (!m_IsPreloading)
		{
			List<int> list = m_StoryIds?.value;
			if (list == null || list.Count == 0)
			{
				status = Status.Success;
				m_Out.Call(flow);
				return;
			}
			m_PendingFlow = flow;
			m_IsPreloading = true;
			status = Status.Running;
			AzurWorld.StoryMgr.PreloadStory(list, OnPreloadEnd);
		}
	}

	private void OnPreloadEnd(bool isSuccess)
	{
		if (m_IsPreloading)
		{
			m_IsPreloading = false;
			status = (isSuccess ? Status.Success : Status.Failure);
			if (isSuccess)
			{
				Flow pendingFlow = m_PendingFlow;
				m_PendingFlow = default;
				m_Out.Call(pendingFlow);
			}
			else
			{
				m_PendingFlow = default;
			}
		}
	}
}
