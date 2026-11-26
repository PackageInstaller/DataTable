using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("触发自定义事件", 0)]
[Category("世界/通用/事件")]
[Description("触发目标Entity的指定自定义事件")]
public class TriggerCustomEvent : WorldFlowNode
{
	[Name("事件ID", 0)]
	public int eventID;

	[GatherPortsCallback]
	[Name("参数类型", 0)]
	public CustomEvent.ParamType paramType;

	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput m_valueInput;

	private FlowInput m_flowInput;

	private FlowOutput m_flowOutput;

	public override string name => $"触发自定义事件[{eventID}]";

	protected override void RegisterPorts()
	{
		m_flowInput = AddFlowInput(" ", OnFlowInput);
		m_flowOutput = AddFlowOutput(" ");
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		switch (paramType)
		{
		case CustomEvent.ParamType.None:
			m_valueInput = null;
			break;
		case CustomEvent.ParamType.Int:
			m_valueInput = AddValueInput<int>("Param");
			break;
		case CustomEvent.ParamType.Float:
			m_valueInput = AddValueInput<float>("Param");
			break;
		case CustomEvent.ParamType.Bool:
			m_valueInput = AddValueInput<bool>("Param");
			break;
		case CustomEvent.ParamType.Vector2:
			m_valueInput = AddValueInput<Vector2>("Param");
			break;
		case CustomEvent.ParamType.Vector3:
			m_valueInput = AddValueInput<Vector3>("Param");
			break;
		case CustomEvent.ParamType.Entity:
			m_valueInput = AddEntityInput<EntityHandle>("Param");
			break;
		}
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_entityInput.value == null)
		{
			m_flowOutput.Call(flow);
			return;
		}
		if (!(m_entityInput.value.entity is AliveEntity aliveEntity))
		{
			m_flowOutput.Call(flow);
			return;
		}
		CustomEventHandler customEventHandler = aliveEntity.handler.customEventHandler;
		switch (paramType)
		{
		case CustomEvent.ParamType.None:
			customEventHandler.Trigger(eventID);
			break;
		case CustomEvent.ParamType.Entity:
			customEventHandler.Trigger(eventID, (m_valueInput as EntityInput<EntityHandle>).value);
			break;
		case CustomEvent.ParamType.Int:
			customEventHandler.Trigger(eventID, (m_valueInput as ValueInput<int>).value);
			break;
		case CustomEvent.ParamType.Float:
			customEventHandler.Trigger(eventID, (m_valueInput as ValueInput<float>).value);
			break;
		case CustomEvent.ParamType.Bool:
			customEventHandler.Trigger(eventID, (m_valueInput as ValueInput<bool>).value);
			break;
		case CustomEvent.ParamType.Vector2:
			customEventHandler.Trigger(eventID, (m_valueInput as ValueInput<Vector2>).value);
			break;
		case CustomEvent.ParamType.Vector3:
			customEventHandler.Trigger(eventID, (m_valueInput as ValueInput<Vector3>).value);
			break;
		}
		m_flowOutput.Call(flow);
	}
}
