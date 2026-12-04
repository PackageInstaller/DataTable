using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("检查在推车范围内", 0)]
[Category("行为树/推车")]
public class BTCT_CheckInPayloadBondary : BT_ConditionTask
{
	[Name("检查在或不在范围内", 0)]
	public bool InBoundary = true;

	private uint mPlayerEntityId;

	protected override string OnInit()
	{
		mPlayerEntityId = 0u;
		return base.OnInit();
	}

	protected override bool OnCheck()
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		if (mPlayerEntityId == 0)
		{
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(Context.AttachedEntityWorld, Context.OwnerEntity);
			if (playerEntityByRole == null)
			{
				return false;
			}
			mPlayerEntityId = playerEntityByRole.ID;
		}
		return InBoundary == singletonComponent.InBoundarySet.Contains(mPlayerEntityId);
	}
}
