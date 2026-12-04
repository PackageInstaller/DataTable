using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查同阵营玩家阵亡数", 0)]
[Category("关卡Trigger/玩家")]
public class Flow_Condition_CheckTeamPlayerDiedCount : Flow_Condition_Base
{
	public ETeam TeamId;

	public int DeadCount;

	public override string name
	{
		get
		{
			if (TeamId != ETeam.NoTeam)
			{
				return $"检查阵营：{((object)TeamId/*cast due to constrained. prefix*/).ToString()} 玩家阵亡数量:{DeadCount}";
			}
			return $"检查任意同阵营玩家阵亡数量:{DeadCount}";
		}
	}
}
