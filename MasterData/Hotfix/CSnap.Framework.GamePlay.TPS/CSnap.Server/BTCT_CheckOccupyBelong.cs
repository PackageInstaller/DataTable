using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("检查占点归属", 0)]
[Category("行为树/占点")]
public class BTCT_CheckOccupyBelong : BT_ConditionTask
{
	[RequiredField]
	[Name("检查归属类型", 0)]
	public BTEnum_CheckOccupyBelongType CheckType = BTEnum_CheckOccupyBelongType.Own;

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
		int ownedTeamGroupId = singletonComponent.OwnedTeamGroupId;
		switch (CheckType)
		{
		case BTEnum_CheckOccupyBelongType.None:
			return 0 >= ownedTeamGroupId;
		case BTEnum_CheckOccupyBelongType.AnyButOne:
			return 0 < ownedTeamGroupId;
		default:
			if (ownedTeamGroupId <= 0)
			{
				return false;
			}
			return CheckType switch
			{
				BTEnum_CheckOccupyBelongType.Own => mGroupId == ownedTeamGroupId, 
				BTEnum_CheckOccupyBelongType.Enemy => mGroupId != ownedTeamGroupId, 
				_ => false, 
			};
		}
	}
}
