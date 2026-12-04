using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查交互事件", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_CheckInteractHandleEvent : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("检查的交互行为")]
	public FlowEnum_InteractHandleEventType CheckHandleEventType = FlowEnum_InteractHandleEventType.Succeed;

	public override string name => CheckHandleEventType switch
	{
		FlowEnum_InteractHandleEventType.Triggered => $"检查交互开始 \n交互物:{CheckEventName} id{InstanceId}", 
		FlowEnum_InteractHandleEventType.Interrupt => $"检查交互失败 \n交互物:{CheckEventName} id{InstanceId}", 
		FlowEnum_InteractHandleEventType.Succeed => $"检查交互完成 \n交互物:{CheckEventName} id{InstanceId}", 
		_ => "检查交互事件", 
	};

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
