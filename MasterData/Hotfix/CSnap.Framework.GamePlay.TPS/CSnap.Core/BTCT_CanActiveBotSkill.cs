using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("能否释放技能(Bot)", 0)]
[Category("行为树/Bot")]
public class BTCT_CanActiveBotSkill : BT_ConditionTask
{
	public BBParameter<int> AbilitySlotType;

	public BBParameter<float> Delay;

	protected override bool OnCheck()
	{
		bool result = false;
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null)
		{
			AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
			float aIRoleSkillRateAttrByAiId = iConfigData.GetAIRoleSkillRateAttrByAiId(component.AiId);
			if ((float)Random.Range(0, 1) > aIRoleSkillRateAttrByAiId)
			{
				return result;
			}
			Delay.value = iConfigData.GetAIRoleSkillDelayAttrByAiId(component.AiId);
		}
		if (CanActiveSkill(EAbilitySlotType.BigSkill))
		{
			result = true;
			AbilitySlotType.value = 5;
		}
		else if (CanActiveSkill(EAbilitySlotType.Dash))
		{
			result = true;
			AbilitySlotType.value = 2;
		}
		else
		{
			AbilitySlotType.value = 0;
		}
		return result;
	}

	private bool CanActiveSkill(EAbilitySlotType slotType)
	{
		if (!(AbilityUtils.GetAbilitySlotAbility(Context.AttachedEntityWorld, Context.OwnerEntity.ID, slotType) is AbilityBase abilityBase) || abilityBase.GetCDModule().GetUsageCount() <= 0)
		{
			return false;
		}
		int triggerPassiveID = abilityBase.GetAbilityCfg().TriggerPassiveID;
		return PassiveSkillUtils.IsPassiveSkillExist(Context.AttachedEntityWorld, Context.OwnerEntity.ID, triggerPassiveID);
	}
}
