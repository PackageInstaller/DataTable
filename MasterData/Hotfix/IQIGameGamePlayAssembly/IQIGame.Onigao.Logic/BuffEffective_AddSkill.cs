using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_AddSkill : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public int skillID;

		public int lv;

		public bool isFormula;

		public int baseSkill;

		public override void OnReset()
		{
			base.OnReset();
			skillID = 0;
			lv = 0;
			isFormula = false;
			baseSkill = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		if (rData.param.Count > 0)
		{
			ConfigData configData = ClassPool.Get<ConfigData>();
			configData.skillID = rData.param.get_Item(0);
			if (rData.param.Count > 1)
			{
				configData.lv = rData.param.get_Item(1);
			}
			if (rData.param.Count > 2)
			{
				configData.isFormula = rData.param.get_Item(2) == 1;
			}
			if (rData.param.Count > 3)
			{
				configData.baseSkill = rData.param.get_Item(3);
			}
			rData.userData = configData;
		}
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (!(rConfig.userData is ConfigData configData))
		{
			return;
		}
		BuffComponent target = rContext.buff.target;
		SkillComponent component = target.unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		if (component == null)
		{
			return;
		}
		SkillConfig config = SkillFactory.GetConfig(configData.skillID);
		if (config != null)
		{
			int lv = 1;
			if (configData.isFormula)
			{
				lv = Formula.Calculate<LFloat>(configData.lv, rContext.buff.maker?.unit, target.unit);
			}
			else if (configData.lv > 0)
			{
				lv = configData.lv;
			}
			Skill skill = SkillFactory.CreateSkill(configData.skillID, config, lv, target.unit);
			if (configData.baseSkill > 0 && component.TryGetSkill(configData.baseSkill, out var skill2))
			{
				skill.baseSkill = skill2;
			}
			if (component.AddSkill(skill))
			{
				rContext.result = skill;
			}
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		BuffComponent target = rContext.buff.target;
		if (rContext.result is Skill rSkill)
		{
			target.unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).RemoveSkill(rSkill);
		}
	}
}
