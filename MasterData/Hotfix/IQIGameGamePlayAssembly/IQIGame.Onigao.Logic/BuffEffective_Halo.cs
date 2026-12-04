using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_Halo : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public ETargetRelation targetRelation;

		public LFloat haloRadius;

		public int buffId;

		public override void OnReset()
		{
			base.OnReset();
			targetRelation = ETargetRelation.None;
			haloRadius = 0;
			buffId = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.param.Count > 2)
		{
			configData.targetRelation = ((rData.param.get_Item(0) == 1) ? ETargetRelation.OurSide : ETargetRelation.Enemy);
			configData.haloRadius = new LFloat(isUseRawVal: true, rData.param.get_Item(1));
			configData.buffId = rData.param.get_Item(2);
		}
		else
		{
			LogGame.LogError($"光环buff[{rData.id}]参数错误，需要3个参数，分别是目标关系、半径、光环buffID");
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (!(rConfig.userData is ConfigData configData))
		{
			return;
		}
		BuffComponent target = rContext.buff.target;
		if (target != null)
		{
			HaloComponent haloComponent = target.unit.GetComponent<HaloComponent>(ETComponentType.HaloComponent);
			if (haloComponent == null)
			{
				haloComponent = target.unit.AddComponent<HaloComponent>(ETComponentType.HaloComponent);
			}
			rContext.result = haloComponent.AddHalo(rContext.buff.guid, configData.targetRelation, configData.buffId, configData.haloRadius);
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData)
		{
			HaloComponent component = rContext.buff.target.unit.GetComponent<HaloComponent>(ETComponentType.HaloComponent);
			if (component != null && rContext.result != null)
			{
				int mainHaloId = (int)rContext.result;
				component.RemoveHalo(mainHaloId);
			}
		}
	}
}
