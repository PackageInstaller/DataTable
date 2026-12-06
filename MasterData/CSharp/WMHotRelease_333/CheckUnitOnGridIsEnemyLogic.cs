public class CheckUnitOnGridIsEnemyLogic : BaseSkillLogic
{
	private int _buffId = -1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseBuffDriver baseBuffDriver = _grid.BuffContainer.GetStatus(_buffId) as BaseBuffDriver;
		UnitForces attackerForce = baseBuffDriver.AttackerForce;
		if (_grid.curUnit.IsEnemyForce(attackerForce))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
