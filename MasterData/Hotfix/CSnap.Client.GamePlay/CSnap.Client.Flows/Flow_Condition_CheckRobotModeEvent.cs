using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听机器人获得控制权事件", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckRobotModeEvent : Flow_Condition_Base
{
	[Header("队伍ID")]
	public int TeamGroupId = 1;

	public override string name => $"机器人获得控制权【{TeamGroupId}】检查点";
}
