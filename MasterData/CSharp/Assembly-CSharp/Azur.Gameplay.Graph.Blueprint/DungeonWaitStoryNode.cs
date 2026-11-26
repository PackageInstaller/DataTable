using Azur.Gameplay.Core;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("等待Story结束", 0)]
[Category("世界/副本")]
[Description("等待Story播放完毕（StoryEnd事件）后再继续流程")]
public class DungeonWaitStoryNode : WorldFlowNode
{
	private ValueInput<int> m_StoryId;

	private FlowOutput m_Out;

	private Flow m_PendingFlow;

	private bool m_HasPendingFlow;

	protected override void RegisterPorts()
	{
		m_StoryId = AddValueInput<int>("播放剧情Id");
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		graph.RegisterGraphSendEvent(EGraphSendEventType.StoryEnd, OnStoryEnd);
	}

	protected override void OnStop()
	{
		graph.UnRegisterGraphSendEvent(EGraphSendEventType.StoryEnd, OnStoryEnd);
		m_HasPendingFlow = false;
		m_PendingFlow = default;
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_StoryId == null || m_StoryId.value <= 0)
		{
			status = Status.Success;
			m_Out.Call(flow);
		}
		else
		{
			m_PendingFlow = flow;
			m_HasPendingFlow = true;
			status = Status.Running;
		}
	}

	private void OnStoryEnd(EGraphSendEventType eventType, VarList args)
	{
		if (eventType == EGraphSendEventType.StoryEnd && m_HasPendingFlow && args.GetInt(0) == m_StoryId.value)
		{
			m_HasPendingFlow = false;
			status = Status.Success;
			m_Out.Call(m_PendingFlow);
			m_PendingFlow = default;
		}
	}
}
