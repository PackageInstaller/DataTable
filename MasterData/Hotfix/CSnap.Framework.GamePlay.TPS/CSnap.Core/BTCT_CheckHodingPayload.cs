using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("是否在推挡板", 0)]
[Category("行为树/推车")]
public class BTCT_CheckHodingPayload : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		return singletonComponent.HoldingTeamGroupId != 0;
	}
}
