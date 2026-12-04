using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查真人玩家阵营得分数", 0)]
[Category("关卡Trigger/玩家")]
public class Flow_Condition_CheckRealPlayerTeamScoredCount : Flow_Condition_Base
{
	[Header("得分数量")]
	public int ScoreCount;

	public override string name => $"检查真人玩家阵营得分:{ScoreCount}";
}
