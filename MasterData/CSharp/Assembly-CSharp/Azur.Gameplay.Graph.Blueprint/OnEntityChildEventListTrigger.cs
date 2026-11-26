using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("接收其他主体发送的消息(集合型消息节点)", 0)]
[Category("世界/通用/entity")]
[Description("当一个物件内的子物件蓝图产生消息时，接收到了当前主体内子物体发送的部分消息")]
[HasRefreshButton]
public class OnEntityChildEventListTrigger : WorldEventNode
{
	private List<FlowOutput> m_Outputs = new List<FlowOutput>();

	private new EntityHandle aliveEntity;

	private BlueprintsCommonArgs commonArgs;

	private long entityId;

	[Name("事件列表", 0)]
	public List<EEventType> eventTypes = new List<EEventType>();

	protected override void RegisterPorts()
	{
		int count = eventTypes.Count;
		m_Outputs.Clear();
		for (int i = 0; i < count; i++)
		{
			m_Outputs.Add(AddFlowOutput($"EventTrigger {eventTypes.get_Item(i).ToString()}"));
		}
		AddValueOutput("Trigger Entity", () => aliveEntity);
		AddValueOutput("ArgeData", () => commonArgs);
		AddValueOutput("EntityId", () => entityId);
	}

	protected override void OnStop()
	{
		for (int i = 0; i < eventTypes.Count; i++)
		{
			EventManager.RemoveEvent(eventTypes.get_Item(i), OnEvenetTrigger);
		}
	}

	protected override void OnStart()
	{
		for (int i = 0; i < eventTypes.Count; i++)
		{
			EventManager.AddEvent(eventTypes.get_Item(i), OnEvenetTrigger);
		}
	}

	private void OnEvenetTrigger(EEventType type, BaseEventArgs args)
	{
		int num = eventTypes.IndexOf(type);
		if (num > -1 && args is BlueprintsCommonArgs blueprintsCommonArgs)
		{
			aliveEntity = blueprintsCommonArgs.aliveEntity;
			commonArgs = blueprintsCommonArgs;
			entityId = aliveEntity.entity.data.entityId;
			m_Outputs.get_Item(num).Call(default);
		}
	}
}
