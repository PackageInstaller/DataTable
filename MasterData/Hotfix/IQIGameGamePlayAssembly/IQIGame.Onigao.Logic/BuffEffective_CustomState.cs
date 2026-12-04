using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_CustomState : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public EBuffCustomState state;

		public override void OnReset()
		{
			base.OnReset();
			state = EBuffCustomState.Min;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.param.Count > 0)
		{
			configData.state = (EBuffCustomState)rData.param.get_Item(0);
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.ModifyBuffState(configData.state, rContext.buff.maker);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			rContext.buff.target.ModifyBuffState(configData.state, rContext.buff.maker, bAdd: false);
		}
	}
}
