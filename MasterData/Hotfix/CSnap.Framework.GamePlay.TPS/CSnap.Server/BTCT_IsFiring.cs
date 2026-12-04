using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断是否是开火人数一员", 0)]
[Category("行为树/状态检测")]
public class BTCT_IsFiring : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		AIDispatchComponent component = Context.OwnerEntity.GetComponent<AIDispatchComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return (component.DispatchRole.CompleteBattleRole & EAIBattleRole.Firing) != 0;
	}
}
