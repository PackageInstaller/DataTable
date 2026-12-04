using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听机器人争夺中事件", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckRobotContention : Flow_Condition_Base
{
	public override string name => "争夺中事件";
}
