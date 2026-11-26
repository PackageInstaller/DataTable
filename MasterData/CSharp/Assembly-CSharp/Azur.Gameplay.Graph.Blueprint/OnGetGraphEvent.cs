using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("收到蓝图或者行为树消息", 0)]
[Category("世界/通用/事件")]
[Description("当目标Entity受到伤害时触发。目标Entity的伤害事件注册仅在蓝图创建时注入。")]
[HasRefreshButton]
public class OnGetGraphEvent : WorldEventNode
{
	private List<FlowOutput> m_flowOutputs = new List<FlowOutput>();

	[Name("接收到的消息名", 0)]
	public List<EGraphEvent> m_graphEvent = new List<EGraphEvent>();

	private int m_senderWorldMapId;

	protected override void RegisterPorts()
	{
		m_flowOutputs.Clear();
		for (int i = 0; i < m_graphEvent.Count; i++)
		{
			m_flowOutputs.Add(AddFlowOutput($"Event {i}"));
		}
		AddValueOutput("发送者worldMapId", GetSenderWorldMapId);
	}

	private int GetSenderWorldMapId()
	{
		return m_senderWorldMapId;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < m_graphEvent.Count; i++)
		{
			if (m_graphEvent.get_Item(i) == EGraphEvent.OnRandomEvtSendToBlueprintEvt)
			{
				string text = ((null != graphAgent) ? graphAgent.name : string.Empty);
				RandomEventLog.Print("[" + text + "] OnGraphStarted_");
			}
			EventAdapter<EGraphEvent>.instance.Listen(m_graphEvent.get_Item(i), OnAcceptGraphEvent, 1);
		}
	}

	protected override void OnStop()
	{
		for (int i = 0; i < m_graphEvent.Count; i++)
		{
			EventAdapter<EGraphEvent>.instance.Cancel(m_graphEvent.get_Item(i), OnAcceptGraphEvent);
		}
	}

	public void OnAcceptGraphEvent(EGraphEvent graphEvent, VarList eventArgs)
	{
		int num = CheckEventValid(graphEvent, eventArgs);
		if (num >= 0)
		{
			status = Status.Running;
			string arg = ((null != graphAgent) ? graphAgent.name : string.Empty);
			RandomEventLog.Print($"[{arg}] OnAcceptGraphEvent_[{graphEvent}]");
			m_flowOutputs.get_Item(num).Call(default);
			status = Status.Success;
		}
	}

	private int CheckEventValid(EGraphEvent graphEvent, VarList eventArgs)
	{
		int num = m_graphEvent.IndexOf(graphEvent);
		if (num < 0)
		{
			return -1;
		}
		if (eventArgs == null)
		{
			return -1;
		}
		int entityId = eventArgs.GetInt(0);
		IGraphEvtArgs graphEvtArgs = eventArgs.GetObject(2) as IGraphEvtArgs;
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		if (AzurWorld.RandomEvtMgr.IsEntityBelong(blackBoardValue, entityId))
		{
			return num;
		}
		if (!(graphEvtArgs is RandomEvtGraphArgs randomEvtGraphArgs) || randomEvtGraphArgs.evtId != blackBoardValue)
		{
			return -1;
		}
		return num;
	}
}
