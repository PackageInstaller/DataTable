using System.Collections.Generic;
using cfg.common;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.BulletPropertyChange)]
public class BulletPropertyChangeBuff : BuffBase
{
	private BulletPropertyModifier _bulletPropertyModifier;

	protected override void OnExecute()
	{
		if (buffModel.buffCfg.LogicParamA.Count >= 1 && buffModel.buffCfg.LogicParamB.Count >= 1 && buffModel.buffCfg.LogicParamC.Count >= 1)
		{
			int bulletTags = buffModel.buffCfg.LogicParamA[0];
			EModifyType modifyType = (EModifyType)buffModel.buffCfg.LogicParamB[0];
			EPropertyEnum property = (EPropertyEnum)buffModel.buffCfg.LogicParamC[0];
			float modifyNum = (float)buffModel.buffCfg.EffectParamA[0] * 0.001f;
			BulletPropertyModifier bulletPropertyModifier = new BulletPropertyModifier
			{
				bulletTags = bulletTags,
				modifyType = modifyType,
				modifyNum = modifyNum,
				property = property
			};
			_bulletPropertyModifier = bulletPropertyModifier;
		}
	}

	public float ApplyModifier(List<int> bulletTags, float value, EPropertyEnum propertyEnum)
	{
		float num = value;
		if (bulletTags.Contains(_bulletPropertyModifier.bulletTags) && propertyEnum == _bulletPropertyModifier.property)
		{
			num = _bulletPropertyModifier.ApplyPropertyModifier(_bulletPropertyModifier.bulletTags, num, stack);
		}
		return num;
	}

	public BulletPropertyModifier GetAoeModifier()
	{
		return _bulletPropertyModifier;
	}

	public override void Reset()
	{
		base.Reset();
		_bulletPropertyModifier = default;
	}
}
