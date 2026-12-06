public class ChangeAttackTargetDefenseLogic : BaseSkillLogic
{
	private int _addPercent;

	private int _addValue;

	private int _setValue = -1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_addPercent = int.Parse(data.SkillParamDic.get_Item("add_percent").ToString());
		_addValue = int.Parse(data.SkillParamDic.get_Item("add_value").ToString());
		if (data.SkillParamDic.ContainsKey("set_value"))
		{
			_setValue = int.Parse(data.SkillParamDic.get_Item("set_value").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(_unit.model.dynamicId);
		if (_addPercent != 0)
		{
			previewUnit.TargetDefenseChangePercent += _addPercent;
		}
		if (_addValue != 0)
		{
			previewUnit.TargetDefenseChangeValue += _addValue;
		}
		if (_setValue > -1)
		{
			previewUnit.SetCalcDefense = _setValue;
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
