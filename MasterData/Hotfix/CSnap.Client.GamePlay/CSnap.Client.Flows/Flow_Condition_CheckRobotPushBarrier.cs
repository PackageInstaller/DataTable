using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听机器人推车检查", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckRobotPushBarrier : Flow_Condition_Base
{
	[Header("队伍ID")]
	public int TeamGroupId = 1;

	public override string name => $"监听机器人推车【{TeamGroupId}】检查点";
}
