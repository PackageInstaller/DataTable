using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_ReplaceSkill : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public int skillID;

		public int replaceID;

		public override void OnReset()
		{
			base.OnReset();
			skillID = 0;
			replaceID = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		if (rData.param.Count > 1)
		{
			ConfigData configData = ClassPool.Get<ConfigData>();
			configData.skillID = rData.param.get_Item(0);
			configData.replaceID = rData.param.get_Item(1);
			rData.userData = configData;
		}
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.replaceSkill.set_Item(configData.skillID, configData.replaceID);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.replaceSkill.Remove(configData.skillID);
		}
	}
}
