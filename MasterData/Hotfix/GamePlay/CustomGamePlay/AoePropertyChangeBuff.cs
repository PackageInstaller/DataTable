using System.Collections.Generic;
using cfg.common;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.AoePropertyChange)]
public class AoePropertyChangeBuff : BuffBase
{
	private AoePropertyModifier _aoePropertyModifier;

	protected override void OnExecute()
	{
		if (AttchWorld != null && (AttchWorld.IsRunningDedicatedServer() || AttchWorld.IsStandalone) && buffModel.buffCfg.LogicParamA.Count >= 1 && buffModel.buffCfg.LogicParamB.Count >= 1 && buffModel.buffCfg.LogicParamC.Count >= 1)
		{
			int aoeTags = buffModel.buffCfg.LogicParamA[0];
			EModifyType modifyType = (EModifyType)buffModel.buffCfg.LogicParamB[0];
			EPropertyEnum property = (EPropertyEnum)buffModel.buffCfg.LogicParamC[0];
			float modifyNum = (float)buffModel.buffCfg.EffectParamA[0] * 0.001f;
			AoePropertyModifier aoePropertyModifier = new AoePropertyModifier
			{
				aoeTags = aoeTags,
				modifyType = modifyType,
				modifyNum = modifyNum,
				property = property
			};
			_aoePropertyModifier = aoePropertyModifier;
		}
	}

	public float ApplyModifier(List<int> aoeTags, float value, EPropertyEnum propertyEnum)
	{
		float num = value;
		for (int i = 0; i < aoeTags.Count; i++)
		{
		}
		if (aoeTags.Contains(_aoePropertyModifier.aoeTags) && propertyEnum == _aoePropertyModifier.property)
		{
			num = _aoePropertyModifier.ApplyPropertyModifier(_aoePropertyModifier.aoeTags, num, stack);
		}
		return num;
	}

	public AoePropertyModifier GetAoeModifier()
	{
		return _aoePropertyModifier;
	}

	public override void Reset()
	{
		base.Reset();
		_aoePropertyModifier = default;
	}
}
