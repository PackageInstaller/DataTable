using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听杀怪竞速模式状态变化", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_ListenMonsterKillModeStageChange : Flow_Condition_Base
{
	[Header("监听阶段枚举")]
	public MonsterKillStageEnum KillStageEnum;

	public override string name => $"监听杀怪竞速模式状态变化：监听：{KillStageEnum}";
}
