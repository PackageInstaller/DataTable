public class SetAttackAttributeLogic : BaseSkillLogic
{
	private AttributeType _type;

	private int _setValue;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_type = (AttributeType)int.Parse(data.SkillParamDic.get_Item("attribute_type").ToString());
		_setValue = int.Parse(data.SkillParamDic.get_Item("set_value").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(_unit.model.dynamicId);
		if (previewUnit.SetAttributeInfo.ContainsKey(_type))
		{
			previewUnit.SetAttributeInfo.set_Item(_type, (float)_setValue);
		}
		else
		{
			previewUnit.SetAttributeInfo.Add(_type, _setValue);
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
