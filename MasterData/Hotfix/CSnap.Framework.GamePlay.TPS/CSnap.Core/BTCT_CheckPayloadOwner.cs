using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("检查推车归属", 0)]
[Category("行为树/推车")]
public class BTCT_CheckPayloadOwner : BT_ConditionTask
{
	[RequiredField]
	[Name("检查归属类型", 0)]
	public BTEnum_CheckPayloadOwnerType CheckType = BTEnum_CheckPayloadOwnerType.Teammate;

	private uint mGroupId;

	protected override string OnInit()
	{
		mGroupId = 0u;
		return base.OnInit();
	}

	protected override bool OnCheck()
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		uint ownedTeamGroupId = singletonComponent.GetOwnedTeamGroupId();
		if (CheckType == BTEnum_CheckPayloadOwnerType.None)
		{
			return ownedTeamGroupId == 0;
		}
		if (BTEnum_CheckPayloadOwnerType.Both == CheckType)
		{
			return 999 == ownedTeamGroupId;
		}
		if (BTEnum_CheckPayloadOwnerType.AnyButOne == CheckType)
		{
			if (ownedTeamGroupId != 0)
			{
				return 999 != ownedTeamGroupId;
			}
			return false;
		}
		if (mGroupId == 0)
		{
			mGroupId = TeamUtils.GetTeamGroupId(Context.AttachedEntityWorld, Context.OwnerEntity);
		}
		if (mGroupId == 0)
		{
			return false;
		}
		if (BTEnum_CheckPayloadOwnerType.Teammate == CheckType)
		{
			return ownedTeamGroupId == mGroupId;
		}
		if (BTEnum_CheckPayloadOwnerType.Enemy == CheckType)
		{
			if (ownedTeamGroupId != 0 && 999 != ownedTeamGroupId)
			{
				return mGroupId != ownedTeamGroupId;
			}
			return false;
		}
		return false;
	}
}
