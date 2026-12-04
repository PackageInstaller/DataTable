using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断战斗状态", 0)]
[Description("判断AI是否在某一战斗状态，例如Idle，Ready，Investigation，Combat，CombatInvestigation")]
[Category("行为树/状态检测")]
public class BTCT_CombatState : BT_ConditionTask
{
	[Name("战斗状态", 0)]
	public AICombatSate CombatState;

	[Name("非Ready和Idle便通过", 0)]
	public bool AnyInCombatIsOK;

	[Name("打印当前战斗状态", 0)]
	public bool PrintCombatState;

	protected override bool OnCheck()
	{
		AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent, Game>();
		AIReplicationStateComponent component2 = Context.OwnerEntity.GetComponent<AIReplicationStateComponent, Game>();
		if (component == null || component2 == null)
		{
			return false;
		}
		_ = PrintCombatState;
		if (AnyInCombatIsOK)
		{
			AICombatSate currentCombatState = component2.CurrentCombatState;
			if (currentCombatState == AICombatSate.Combat || currentCombatState == AICombatSate.Guard)
			{
				return true;
			}
		}
		else if (component2.CurrentCombatState == CombatState)
		{
			return true;
		}
		return false;
	}
}
