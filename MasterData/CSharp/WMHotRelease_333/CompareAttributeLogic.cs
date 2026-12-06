using System;
using System.Collections.Generic;

public class CompareAttributeLogic : BaseSkillLogic
{
	private AttributeType _selfAttri;

	private AttributeType _targetAttri;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_selfAttri = (AttributeType)int.Parse(data.SkillParamDic.get_Item("self_attribute").ToString());
		_targetAttri = (AttributeType)int.Parse(data.SkillParamDic.get_Item("target_attribute").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		int num = _unit.model.GetDynamic(_selfAttri);
		if (data.PreviewUnits.ContainsKey(_unit.model.dynamicId))
		{
			Dictionary<AttributeType, float> attributeDic = data.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic;
			if (attributeDic.ContainsKey(_selfAttri))
			{
				num = Convert.ToInt32(attributeDic.get_Item(_selfAttri));
			}
		}
		int num2 = inputData.Target.model.GetDynamic(_targetAttri);
		if (data.PreviewUnits.ContainsKey(inputData.Target.model.dynamicId))
		{
			Dictionary<AttributeType, float> attributeDic2 = data.PreviewUnits.get_Item(inputData.Target.model.dynamicId).AttributeDic;
			if (attributeDic2.ContainsKey(_targetAttri))
			{
				num2 = Convert.ToInt32(attributeDic2.get_Item(_targetAttri));
			}
		}
		if (num > num2)
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}

	public override void Clear()
	{
		base.Clear();
		_selfAttri = AttributeType.None;
		_targetAttri = AttributeType.None;
	}
}
