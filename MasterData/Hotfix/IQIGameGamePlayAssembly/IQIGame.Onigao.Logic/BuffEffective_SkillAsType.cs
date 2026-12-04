using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_SkillAsType : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public ESkillType oldType;

		public ESkillType newType;

		public override void OnReset()
		{
			base.OnReset();
			oldType = ESkillType.None;
			newType = ESkillType.None;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		if (rData.param.Count > 1)
		{
			ConfigData configData = ClassPool.Get<ConfigData>();
			configData.oldType = (ESkillType)(1 << rData.param.get_Item(0));
			configData.newType = (ESkillType)(1 << rData.param.get_Item(1));
			rData.userData = configData;
		}
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.AddSkillAsType(configData.oldType, configData.newType);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.RemoveSkillAsType(configData.oldType, configData.newType);
		}
	}
}
