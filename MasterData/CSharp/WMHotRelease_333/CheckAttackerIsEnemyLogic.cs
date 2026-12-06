public class CheckAttackerIsEnemyLogic : BaseSkillLogic
{
	private int _buffId = -1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (inputData.Attacker == null)
		{
			return PerformData.NextPerform[0];
		}
		UnitForces force;
		if (_grid != null)
		{
			BaseBuffDriver baseBuffDriver = _grid.BuffContainer.GetStatus(_buffId) as BaseBuffDriver;
			force = baseBuffDriver.AttackerForce;
		}
		else
		{
			force = _unit.model.unitForce;
		}
		if (inputData.Attacker.model.IsEnemyForce(force))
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
