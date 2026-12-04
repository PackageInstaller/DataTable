using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("等待游戏阶段", 0)]
[Category("游戏阶段")]
public class Flow_Condition_WaitMatchPhase : Flow_Condition_Base
{
	[Header("配置的阶段id")]
	public EGameMatchPhaseExtend EGameMatchPhase;

	public override string name => $"等待游戏阶段 目标阶段：{EGameMatchPhase}";
}
