using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导通知服务端执行哪个Guide", 0)]
[Category("客户端/引导操作")]
[Description("这个组件用于在没有客户端强引导的情况下需要触发服务端引导的用的")]
public class Flow_Guide_Action_Notify_Server : Flow_Guide_Action_UIBase
{
	[Header("需要服务端执行的引导id")]
	public int GuideGroupId;

	[Header("需要服务端执行的引导id")]
	public int GuideStepId;

	public override string name => "通知服务端执行哪一步Guide";

	public override void Invoke()
	{
		Signals.Get<FlowGuideTriggerServerSignal>().Dispatch(GuideGroupId, GuideStepId, null);
	}
}
