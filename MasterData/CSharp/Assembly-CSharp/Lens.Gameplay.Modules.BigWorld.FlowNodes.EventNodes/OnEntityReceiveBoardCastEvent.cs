using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity收到广播事件", 0)]
[Category("Events")]
[Description("当目标Entity收到广播事件时触发。")]
public class OnEntityReceiveBoardCastEvent : EventNode
{
	[Name("事件类型", 0)]
	public EBoardCastEventType eventType;

	[Name("事件自定义值", 0)]
	public int eventValue;

	private FlowOutput o;

	private EntityHandle triggeredEntity;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput(" ");
		AddValueOutput("自定义值", () => eventValue);
		AddValueOutput("Entity", () => triggeredEntity);
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		graph.entity.entity.handler?.boardCastEventHandler.Add(eventReviece);
		triggeredEntity = graph.entity;
	}

	private void eventReviece(EBoardCastEventType type, int value)
	{
		if (type == eventType && value == eventValue)
		{
			o.Call(default);
		}
	}
}
