using CSnap.Core;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导全局启动节点(On Start)", 0)]
[Category("客户端/引导条件")]
[Description("这个是引导的起点，用于激活引导数据和开始流程的")]
[Color("4a86e8")]
public class Flow_Guide_GlobalCheck : StartEvent
{
	public override void OnPostGraphStarted()
	{
		MonoSingleton<GuideManager>.Instance.SetCurrentFlowName(flowGraph.name);
		base.OnPostGraphStarted();
	}
}
