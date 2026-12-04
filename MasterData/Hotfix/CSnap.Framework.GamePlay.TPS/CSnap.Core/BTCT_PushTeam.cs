using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("获取当前推车队伍", 0)]
[Description("仅队伍唯一时返回true")]
[Category("行为树/推车")]
public class BTCT_PushTeam : BT_ConditionTask
{
	public BBParameter<int> Team;

	protected override bool OnCheck()
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		Team.value = (int)singletonComponent.OwnedTeamGroupId;
		if (Team.value > 0)
		{
			return Team.value < 999;
		}
		return false;
	}
}
