using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查同阵营玩家得分数", 0)]
[Category("关卡Trigger/玩家")]
public class Flow_Condition_CheckTeamPlayerScoredCount : Flow_Condition_Base
{
	[Header("队伍id")]
	public ETeam TeamId;

	[Header("得分数量")]
	public int ScoreCount;

	public override string name
	{
		get
		{
			if (TeamId != ETeam.NoTeam)
			{
				return $"检查阵营：{((object)TeamId/*cast due to constrained. prefix*/).ToString()} 玩家得分数量:{ScoreCount}";
			}
			return $"检查任意同阵营玩家得分数量:{ScoreCount}";
		}
	}
}
