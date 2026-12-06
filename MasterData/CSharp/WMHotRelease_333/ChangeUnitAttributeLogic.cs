using UnityEngine;

public class ChangeUnitAttributeLogic : BaseSkillLogic
{
	private AttributeType _type;

	private AttributeType _baseAttribute;

	private int _addPercent;

	private int _addValue;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_type = (AttributeType)int.Parse(data.SkillParamDic.get_Item("attribute_type").ToString());
		_addPercent = int.Parse(data.SkillParamDic.get_Item("add_percent").ToString());
		_addValue = int.Parse(data.SkillParamDic.get_Item("add_value").ToString());
		if (data.SkillParamDic.ContainsKey("base_attribute"))
		{
			_baseAttribute = (AttributeType)int.Parse(data.SkillParamDic.get_Item("base_attribute").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		int num = _addValue;
		if (_addPercent != 0)
		{
			int num2 = (int)Mathf.Sign(_addPercent);
			int num3 = Mathf.Abs(_addPercent);
			AttributeType type = _type;
			if (_baseAttribute != AttributeType.None)
			{
				type = _baseAttribute;
			}
			num = Mathf.FloorToInt((float)(target.model.GetOrigin(type) * num3) * 0.01f) * num2;
		}
		if (num != 0)
		{
			RawChangeAttributeCommand.CreateAndExcute(data, target.model.dynamicId, target, _type, num);
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_type = AttributeType.None;
		_addPercent = 0;
		_addValue = 0;
	}
}
