using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_Shield : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public int type;

		public int param;

		public override void OnReset()
		{
			base.OnReset();
			type = 0;
			param = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		if (rData.param.Count > 0)
		{
			configData.type = rData.param.get_Item(0);
		}
		if (rData.param.Count > 1)
		{
			configData.param = rData.param.get_Item(1);
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (rConfig.userData is ConfigData configData)
		{
			BuffComponent target = rContext.buff.target;
			LFloat lFloat = LFloat.zero;
			switch (configData.type)
			{
			case 1:
				lFloat = Formula.Calculate<LFloat>(configData.param, rContext.buff.maker?.unit, target.unit);
				break;
			case 2:
				lFloat = nRuntimeParam.ToLFloat();
				break;
			}
			uint item = target.shield.AddShield(lFloat, rContext.buff);
			if (rContext.result is List<uint> list)
			{
				list.Add(item);
				return;
			}
			List<uint> list2 = new List<uint>();
			list2.Add(item);
			rContext.result = list2;
		}
	}

	protected override void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		base.OnDeActive(rContext, rConfig);
		BuffComponent target = rContext.buff.target;
		if (rContext.result is List<uint> { Count: >0 } list)
		{
			target.shield.RemoveShield(list.get_Item(0));
		}
	}
}
