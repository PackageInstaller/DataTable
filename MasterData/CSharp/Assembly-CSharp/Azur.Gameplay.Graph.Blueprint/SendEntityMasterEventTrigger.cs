using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("向其他主体发送消息", 0)]
[Category("世界/通用/entity")]
[Description("当一个物件内的子物件蓝图产生消息时，向当前物件的主体发送一条事件消息")]
public class SendEntityMasterEventTrigger : WorldEventNode
{
	private FlowInput m_InputFlow;

	public new EntityInput<EntityHandle> aliveEntity;

	public BBParameter<int> m_blankParam = 0;

	[Name("触发相关事件", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EEventType eventType;

	[Name("触发事件自定义ID", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int eventId;

	protected override void RegisterPorts()
	{
		m_InputFlow = AddFlowInput("Over Event", OverEventStart);
		aliveEntity = AddEntityInput<EntityHandle>("Entity");
	}

	private void OverEventStart(Flow f)
	{
		BlueprintsCommonArgs blueprintsCommonArgs = ClassManager.Get<BlueprintsCommonArgs>();
		blueprintsCommonArgs.aliveEntity = aliveEntity.value;
		blueprintsCommonArgs.commonParam = m_blankParam.value;
		blueprintsCommonArgs.eventId = eventId;
		EventManager.Dispatch(eventType, blueprintsCommonArgs);
		ClassManager.Free(blueprintsCommonArgs);
	}
}
