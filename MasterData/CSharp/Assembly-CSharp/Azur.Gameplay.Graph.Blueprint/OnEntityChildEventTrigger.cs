using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("接收到其他子物件发送消息(单个配置消息节点)", 0)]
[Category("世界/通用/entity")]
[Description("当一个物件内的子物件蓝图产生消息时，接收到了当前主体内子物体发送的部分消息")]
public class OnEntityChildEventTrigger : WorldEventNode
{
	private FlowOutput m_Output;

	private new EntityHandle aliveEntity;

	private BlueprintsCommonArgs commonArgs;

	private long entityId;

	[Name("触发相关事件", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EEventType eventType;

	protected override void RegisterPorts()
	{
		m_Output = AddFlowOutput("EventTrigger");
		AddValueOutput("Trigger Entity", () => aliveEntity);
		AddValueOutput("ArgeData", () => commonArgs);
		AddValueOutput("EntityId", () => entityId);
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
		if (args is BlueprintsCommonArgs blueprintsCommonArgs)
		{
			aliveEntity = blueprintsCommonArgs.aliveEntity;
			commonArgs = blueprintsCommonArgs;
			entityId = aliveEntity.entity.data.entityId;
			m_Output.Call(default);
		}
	}
}
