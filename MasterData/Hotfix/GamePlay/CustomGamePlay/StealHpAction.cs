using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.StealHp)]
public class StealHpAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient())
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		BaseCombatActorComponent component = OwnerWorld.GetEntity(num).GetComponent<BaseCombatActorComponent, Game>();
		if (component != null && component.BaseCombatActor != null && component.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
		{
			ApplyDamageInfo cacheApplyDamageInfo = combatBasePawnActor.GetCacheApplyDamageInfo();
			if (cacheApplyDamageInfo != null)
			{
				float x = cacheApplyDamageInfo.DamageNum * Config.ActionParamA.GetByIndex(0) * 0.001f;
				float b = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
				float changeValue = math.clamp(x, 0f, b);
				GamePlayStaticUtils.ChangeProperty(OwnerWorld, num, EPropertyEnum.Health, changeValue);
			}
		}
	}
}
