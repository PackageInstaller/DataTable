using System.Collections.Generic;

public class KV2AI : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AITeleportState, typeof(KV2TeleportState));
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState, typeof(KV2ReadyAttackState));
		AIAddState(AIState.AIExtraActionTeleportState, typeof(KV2ExtraActionTeleportState));
	}

	public override bool CheckCanAttackBack()
	{
		if (!CheckHadAmmo(_unit))
		{
			return false;
		}
		return true;
	}

	public static bool CheckHadAmmo(BaseUnitCtrl unit)
	{
		List<SkillInfo> tacticsSkill = unit.model.TacticsSkill;
		if (tacticsSkill == null || tacticsSkill.Count == 0)
		{
			return true;
		}
		if (tacticsSkill != null && tacticsSkill.Count > 0)
		{
			PassiveSkillCtrl passiveSkillCtrl = null;
			for (int i = 0; i < tacticsSkill.Count; i++)
			{
				if (tacticsSkill.get_Item(i).ID == 40174)
				{
					passiveSkillCtrl = unit.skillCtrl.GetPassiveSkill(40174);
					if (passiveSkillCtrl.IsPausing())
					{
						return true;
					}
					break;
				}
			}
		}
		return unit.BuffContainer.CheckHadBuff(314);
	}
}
