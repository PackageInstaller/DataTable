using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_Morph : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public string resName;

		public int resType;

		public override void OnReset()
		{
			base.OnReset();
			resName = null;
			resType = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.paramStr.Count > 0)
		{
			configData.resName = rData.paramStr.get_Item(0);
		}
		if (rData.param.Count > 0)
		{
			configData.resType = rData.param.get_Item(0);
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			BuffComponent target = rContext.buff.target;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateMorph(target.unit, configData.resName, configData.resType, active: true);
			target.unit.battle.playCtrl.resultCtrl.Add(rPOD);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			BuffComponent target = rContext.buff.target;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateMorph(target.unit, configData.resName, configData.resType, active: false);
			target.unit.battle.playCtrl.resultCtrl.Add(rPOD);
		}
	}
}
