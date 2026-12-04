using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("自身发生交互状态变化", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
public class Flow_Condition_InteractHandleStateChangeSelf : Flow_Condition_Base
{
	public override string name => "检测发生交互状态变化";

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
