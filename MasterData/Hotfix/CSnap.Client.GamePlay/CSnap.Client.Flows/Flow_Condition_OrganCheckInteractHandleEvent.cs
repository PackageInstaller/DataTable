using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-监听子物体交互事件", 0)]
[Category("关卡Trigger/复合机关")]
public class Flow_Condition_OrganCheckInteractHandleEvent : Flow_Condition_Base
{
	[Header("子物体编号，-1表示任意")]
	public int ChildIndex = 1;

	[Header("检查的交互行为")]
	public FlowEnum_InteractHandleEventType CheckHandleEventType = FlowEnum_InteractHandleEventType.Succeed;

	public override string name => CheckHandleEventType switch
	{
		FlowEnum_InteractHandleEventType.Triggered => $"检查编号【{ChildIndex}】交互开始", 
		FlowEnum_InteractHandleEventType.Interrupt => $"检查编号【{ChildIndex}】交互失败", 
		FlowEnum_InteractHandleEventType.Succeed => $"检查编号【{ChildIndex}】交互完成", 
		_ => "检查交互事件", 
	};
}
