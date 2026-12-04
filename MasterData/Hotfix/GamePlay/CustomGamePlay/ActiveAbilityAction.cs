#define LOG_PUBLISH
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ActiveAbilityAction)]
public class ActiveAbilityAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (!OwnerWorld.IsRunningClient() || OwnerWorld.IsStandalone)
		{
			EAbilitySlotType byIndex = (EAbilitySlotType)Config.ActionParamA.GetByIndex(0);
			if (byIndex == EAbilitySlotType.None || byIndex >= EAbilitySlotType.MAX)
			{
				Log.Error($"[ActiveAbilityAction] id:{Config.Id} invalid skill slot {byIndex}");
				return;
			}
			int byIndex2 = Config.ActionParamB.GetByIndex(0);
			int byIndex3 = Config.ActionParamC.GetByIndex(0);
			RealActiveAbility(OwnerWorld, entityId, byIndex, byIndex2, byIndex3);
		}
	}

	private void RealActiveAbility(World world, uint targetEntityId, EAbilitySlotType abilitySlotType, int interruptType, int cdType)
	{
		if (AbilityUtils.IsActivatingAnyAbility(world, targetEntityId))
		{
			if (interruptType == 0)
			{
				return;
			}
			AbilityUtils.TryCancelActivatingAbility(world, targetEntityId);
		}
		AbilityUtils.TryTriggerAbilitySlot(world, targetEntityId, abilitySlotType, cdType > 0, fromPreInput: false, EAbilityActiveReason.AbilitySlotActive, EAbilityInputAction.OtherInvoke, isForce: true);
	}
}
