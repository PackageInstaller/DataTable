using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AccumulateProgressByDamage)]
public class AccumulateEnergyByDamageAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		int byIndex = Config.ActionParamA.GetByIndex(0);
		float num2 = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
		BaseCombatActorComponent component = OwnerWorld.GetEntity(num).GetComponent<BaseCombatActorComponent, Game>();
		if (component != null && component.BaseCombatActor != null && component.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
		{
			float num3 = 0f;
			ApplyDamageInfo cacheApplyDamageInfo = combatBasePawnActor.GetCacheApplyDamageInfo();
			if (cacheApplyDamageInfo != null)
			{
				num3 = cacheApplyDamageInfo.DamageNum * num2;
				EnergyProgressUtil.AccumulateEnergy(OwnerWorld, num, senderId, byIndex, num3, refreshDecreasePreTime: false, forceNetSync: false, syncChangeValue: true);
			}
		}
	}
}
