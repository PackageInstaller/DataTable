using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断开火权", 0)]
[Description("是否拥有开火权，有了开火权才能申请是否能够实际开火，因为有了开火权还要满足当前开火人数小于最大开火人数")]
[Category("行为树/状态检测")]
public class BTCT_HasFireAuth : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		AIDispatchComponent component = Context.EntityActor.OwnerEntity.GetComponent<AIDispatchComponent>();
		if (component == null)
		{
			return false;
		}
		return (component.DispatchRole.CompleteBattleRole & EAIBattleRole.FireAuth) != 0;
	}
}
