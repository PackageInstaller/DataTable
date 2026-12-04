using CustomGamePlay;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Core;

[Name("血量低于阈值", 0)]
[Category("行为树/Bot")]
public class BTCT_IsHealthBelow : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.MaxHealth);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.MaxArmor);
		float num = finalPropertyValue + finalPropertyValue2;
		if (num == 0f)
		{
			return false;
		}
		float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.Health);
		float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.Armor);
		float num2 = finalPropertyValue3 + finalPropertyValue4;
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null)
		{
			float aIRoleEmergencyThresholdAttrByAiId = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld).GetAIRoleEmergencyThresholdAttrByAiId(component.AiId);
			return num2 / num < aIRoleEmergencyThresholdAttrByAiId;
		}
		return false;
	}
}
