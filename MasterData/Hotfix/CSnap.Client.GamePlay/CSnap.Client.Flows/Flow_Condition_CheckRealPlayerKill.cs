using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查真人玩家有新的击杀行为", 0)]
[Category("关卡Trigger/玩家")]
public class Flow_Condition_CheckRealPlayerKill : Flow_Condition_Base
{
	public override string name => "检查真人玩家有新的击杀行为";
}
