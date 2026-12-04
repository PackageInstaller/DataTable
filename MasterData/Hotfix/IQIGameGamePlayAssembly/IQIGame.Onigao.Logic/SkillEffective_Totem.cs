using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Totem : SkillEffective
{
	protected override bool effectiveOne => true;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Totem_ConfigData skillEffective_Totem_ConfigData)
		{
			Unit executor = context.skill.executor;
			BattlePlayController playCtrl = executor.battle.playCtrl;
			Totem totem = UnitFactory.CreateBattleTotem(bornPos: context.selectParam.pos, battle: playCtrl.battle, summoner: context.skill.executor, duration: skillEffective_Totem_ConfigData.duration);
			playCtrl.unitCtrl.AddUnit(totem);
			executor.summon.Add(totem);
			totem.summoner = executor;
			TotemComponent component = totem.GetComponent<TotemComponent>(ETComponentType.TotemComponent);
			component.Initialize(skillEffective_Totem_ConfigData, context);
			TotemResponse totemResponse = ClassPool.Get<TotemResponse>();
			totemResponse.SetUnit(totem, executor);
			totemResponse.effectName = skillEffective_Totem_ConfigData.effectName;
			component.TryActive(SkillEffective_Totem_ConfigData.EActiveType.Now, totemResponse, out var resp);
			totem.OnEnable();
			startResp = resp;
			return totemResponse;
		}
		return null;
	}
}
