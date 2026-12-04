using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("清除按键持久高亮", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ClearKeyHighlight : Flow_Guide_Action_UIBase
{
	public override void Invoke()
	{
		Signals.Get<FlowGuideClearHighLightSignal>().Dispatch();
	}
}
