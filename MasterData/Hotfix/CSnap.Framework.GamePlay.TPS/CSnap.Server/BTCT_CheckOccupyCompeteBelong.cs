using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("检查占点争夺归属", 0)]
[Category("行为树/占点")]
public class BTCT_CheckOccupyCompeteBelong : BT_ConditionTask
{
	[RequiredField]
	[Name("检查归属类型", 0)]
	public BTEnum_CheckOccupyCompeteBelong CheckType = BTEnum_CheckOccupyCompeteBelong.Own;

	private uint mGroupId;

	protected override string OnInit()
	{
		mGroupId = 0u;
		return base.OnInit();
	}

	protected override bool OnCheck()
	{
		if (mGroupId == 0)
		{
			mGroupId = TeamUtils.GetTeamGroupId(Context.AttachedEntityWorld, Context.OwnerEntity);
		}
		OccupyGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		int competeTeamGroupId = singletonComponent.CompeteTeamGroupId;
		bool flag = singletonComponent.CurrentState == OccupyStateEnum.Contention;
		switch (CheckType)
		{
		case BTEnum_CheckOccupyCompeteBelong.None:
			return 0 >= competeTeamGroupId;
		case BTEnum_CheckOccupyCompeteBelong.Competing:
			return flag;
		default:
			if (competeTeamGroupId <= 0)
			{
				return false;
			}
			switch (CheckType)
			{
			case BTEnum_CheckOccupyCompeteBelong.Own:
				if (!flag)
				{
					return competeTeamGroupId == mGroupId;
				}
				return false;
			case BTEnum_CheckOccupyCompeteBelong.Enemy:
				if (!flag)
				{
					return competeTeamGroupId != mGroupId;
				}
				return false;
			default:
				return false;
			}
		}
	}
}
