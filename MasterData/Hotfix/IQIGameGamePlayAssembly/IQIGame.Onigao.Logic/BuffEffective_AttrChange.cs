using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_AttrChange : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public EAttributeType attrType;

		public int value;

		public bool percent;

		public bool formula;

		public override void OnReset()
		{
			base.OnReset();
			attrType = EAttributeType.Min;
			value = 0;
			percent = false;
			formula = false;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.param.Count > 1)
		{
			configData.attrType = (EAttributeType)rData.param.get_Item(0);
			configData.value = rData.param.get_Item(1);
		}
		if (rData.param.Count > 2)
		{
			configData.percent = rData.param.get_Item(2) % 2 == 1;
			configData.formula = rData.param.get_Item(2) / 2 == 1;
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
			AttributeComponent component = target.unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			if (component != null)
			{
				int num = (configData.formula ? Formula.Calculate<LFloat>(configData.value, rContext.buff.maker?.unit, rContext.buff.target.unit).ToInt() : configData.value);
				rContext.result = num;
				component.Add(configData.attrType, num, configData.percent ? EAttributeAddType.Percent : EAttributeAddType.Add);
			}
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		if (rConfig.userData is ConfigData configData)
		{
			AttributeComponent attributeComponent = rContext.buff.target.unit?.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			if (attributeComponent != null && rContext.result != null)
			{
				int num = (int)rContext.result;
				attributeComponent.Add(configData.attrType, -num, configData.percent ? EAttributeAddType.Percent : EAttributeAddType.Add);
			}
		}
	}
}
