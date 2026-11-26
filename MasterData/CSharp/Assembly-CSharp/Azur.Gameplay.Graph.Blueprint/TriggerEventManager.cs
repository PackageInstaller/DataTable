using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法内部发送消息模块", 0)]
[Category("世界/玩法")]
[Description("玩法内部发送消息模块，可以传递自身对象将自身传递出去")]
public class TriggerEventManager : WorldFlowNode
{
	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput<int> m_valueInput;

	private FlowInput m_flowInput;

	[Name("验证用 触发EventId", 0)]
	public int eventID;

	[GatherPortsCallback]
	[Name("参数类型", 0)]
	public EEventType paramType = EEventType.TriggerCommonFailEvent;

	public override string name => $"触发自定义事件[{paramType}]";

	protected override void RegisterPorts()
	{
		m_flowInput = AddFlowInput("Trigger", OnFlowInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_valueInput = AddValueInput<int>("Common Param");
	}

	private void OnFlowInput(Flow flow)
	{
		BlueprintsCommonArgs blueprintsCommonArgs = ClassManager.Get<BlueprintsCommonArgs>();
		blueprintsCommonArgs.aliveEntity = m_entityInput.value;
		blueprintsCommonArgs.commonParam = m_valueInput.value;
		blueprintsCommonArgs.eventId = eventID;
		EventManager.Dispatch(paramType, blueprintsCommonArgs);
		ClassManager.Free(blueprintsCommonArgs);
	}
}
