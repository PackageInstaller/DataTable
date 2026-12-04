using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查自身交互事件", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
public class Flow_Condition_CheckInteractHandleEventSelf : Flow_Condition_Base
{
	[Header("检查的交互行为")]
	public FlowEnum_InteractHandleEventType CheckHandleEventType = FlowEnum_InteractHandleEventType.Succeed;

	public override string name => CheckHandleEventType switch
	{
		FlowEnum_InteractHandleEventType.Triggered => "检查交互开始", 
		FlowEnum_InteractHandleEventType.Interrupt => "检查交互失败", 
		FlowEnum_InteractHandleEventType.Succeed => "检查交互完成", 
		_ => "检查交互事件", 
	};
}
