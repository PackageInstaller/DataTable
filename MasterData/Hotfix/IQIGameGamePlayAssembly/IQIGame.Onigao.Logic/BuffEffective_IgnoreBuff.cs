using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_IgnoreBuff : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public int tag;

		public int count;

		public override void OnReset()
		{
			base.OnReset();
			tag = 0;
			count = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.param.Count > 0)
		{
			configData.tag = rData.param.get_Item(0);
		}
		if (rData.param.Count > 1)
		{
			configData.count = rData.param.get_Item(1);
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.AddIgnore(configData.tag, configData.count);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.RemoveIgnore(configData.tag, configData.count);
		}
	}
}
