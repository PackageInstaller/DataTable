using UnityEngine;

public class ChangeAttackAttributeLogic : BaseSkillLogic
{
	private AttributeType _type;

	private int _addPercent;

	private int _addValue;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_type = (AttributeType)int.Parse(data.SkillParamDic.get_Item("attribute_type").ToString());
		_addPercent = int.Parse(data.SkillParamDic.get_Item("add_percent").ToString());
		_addValue = int.Parse(data.SkillParamDic.get_Item("add_value").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(_unit.model.dynamicId);
		if (_addPercent != 0)
		{
			int num = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_type) * _addPercent) * 0.01f);
			previewUnit.AttributeDic.get_Item(_type) += num;
		}
		if (_addValue != 0)
		{
			previewUnit.AttributeDic.get_Item(_type) += _addValue;
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
