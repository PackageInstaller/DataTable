public class IgnoreDodgeLogic : BaseSkillLogic
{
	private bool _attackerIsSelf = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_attackerIsSelf = data.SkillParamDic.get_Item("attacker_is_self").ToString() == "1";
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl baseUnitCtrl;
		if (_attackerIsSelf)
		{
			if (_grid != null)
			{
				if (!_grid.hasUnit)
				{
					return PerformData.NextPerform[0];
				}
				baseUnitCtrl = UnitManager.Inst.GetUnitCtrl(_grid.curUnit.dynamicId);
			}
			else
			{
				baseUnitCtrl = _unit;
			}
		}
		else
		{
			baseUnitCtrl = inputData.Target;
		}
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(baseUnitCtrl.model.dynamicId);
		previewUnit.IgnoreDodge = true;
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_attackerIsSelf = true;
	}
}
