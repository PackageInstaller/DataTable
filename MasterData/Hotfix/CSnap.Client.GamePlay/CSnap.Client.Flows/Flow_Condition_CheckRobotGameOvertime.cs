using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听对局进入加时事件", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckRobotGameOvertime : Flow_Condition_Base
{
	public override string name => "对局进入加时事件";
}
