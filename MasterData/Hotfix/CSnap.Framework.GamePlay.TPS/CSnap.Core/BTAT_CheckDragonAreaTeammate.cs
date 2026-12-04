using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 检查大小龙区域队友人数", 0)]
[Category("行为树/Bot")]
public class BTAT_CheckDragonAreaTeammate : BT_ConditionTask
{
	public BBParameter<int> MinCount;

	public BBParameter<int> EnoughCount;

	private int teamIndex;

	protected override string OnInit()
	{
		string result = base.OnInit();
		uint teamGroupID = (PawnUtil.GetCombatActor(Context.OwnerEntity) as ITeamAgentGetter).GetTeamGroupID();
		teamIndex = (int)(teamGroupID - 1);
		return result;
	}

	protected override bool OnCheck()
	{
		DragonAreaStateComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<DragonAreaStateComponent>();
		if (singletonComponent == null || singletonComponent.TeamNum == 0)
		{
			return false;
		}
		if (MinCount.value < singletonComponent.TeamNumList.get_Item(teamIndex))
		{
			return singletonComponent.TeamNumList.get_Item(teamIndex) <= EnoughCount.value;
		}
		return false;
	}
}
