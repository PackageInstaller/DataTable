using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法内部接受消息模块", 0)]
[Category("世界/玩法")]
[Description("通常此类消息事件表示当前主体收到了主体开始/结束消息，组的主体消息通常会在一个非常巨大的玩法之内进行从取关系处理")]
public class OnEntityGroupEventTrigger : WorldEventNode
{
	private FlowOutput m_output;

	private FlowOutput m_outputError;

	private EntityHandle m_triggerEntity;

	private EntityInput<EntityHandle> m_inputEntity;

	private BlueprintsCommonArgs m_commonArgs;

	private long m_entityId;

	private int m_outParam;

	[Name("触发相关事件", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EEventType eventType = EEventType.TriggerCommonStartEvent;

	[Name("触发EventId", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public BBParameter<int> eventId = 0;

	[Name("判断Entity", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public bool isCheckSelf;

	public override string name => $"玩法内部接受消息模块(判断Entity：{isCheckSelf})";

	protected override void RegisterPorts()
	{
		m_output = AddFlowOutput("EventTrigger");
		m_outputError = AddFlowOutput("EventTrigger Diff");
		if (isCheckSelf)
		{
			m_inputEntity = AddEntityInput<EntityHandle>("Trigger Entity");
		}
		AddValueOutput("Self Entity", () => entity);
		AddValueOutput("Trigger Entity", () => m_triggerEntity);
		AddValueOutput("ArgeData", () => m_commonArgs);
		AddValueOutput("Param", () => m_outParam);
		if (isCheckSelf)
		{
			AddValueOutput("EntityId", () => m_entityId);
		}
	}

	protected override void OnStop()
	{
		EventManager.RemoveEvent(eventType, OnEvenetTrigger);
	}

	protected override void OnStart()
	{
		EventManager.AddEvent(eventType, OnEvenetTrigger);
	}

	private void OnEvenetTrigger(EEventType type, BaseEventArgs args)
	{
		if (!(args is BlueprintsCommonArgs blueprintsCommonArgs))
		{
			return;
		}
		if (isCheckSelf)
		{
			m_triggerEntity = blueprintsCommonArgs.aliveEntity;
			if (m_triggerEntity == null || m_inputEntity.value.entity.data.entityId != m_triggerEntity.entity.data.entityId)
			{
				return;
			}
			m_entityId = m_triggerEntity.entity.data.entityId;
		}
		m_commonArgs = blueprintsCommonArgs;
		m_outParam = blueprintsCommonArgs.commonParam;
		if (blueprintsCommonArgs.eventId != eventId.value)
		{
			m_outputError.Call(default);
		}
		else
		{
			m_output.Call(default);
		}
	}
}
