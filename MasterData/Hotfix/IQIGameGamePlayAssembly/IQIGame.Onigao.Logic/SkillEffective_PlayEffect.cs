using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_PlayEffect : SkillEffective
{
	protected override bool effectiveOne => true;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		SkillEffective_PlayEffect_ConfigData skillEffective_PlayEffect_ConfigData = (SkillEffective_PlayEffect_ConfigData)data.effectiveConfig.customConfig;
		Unit executor = context.skill.executor;
		executor.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreatePlayEffect(executor, skillEffective_PlayEffect_ConfigData.effectPath, skillEffective_PlayEffect_ConfigData.dummyID, skillEffective_PlayEffect_ConfigData.delay));
		return null;
	}
}
