public class SetTargetCanNotAttackBackLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		data.CanAttackBack = false;
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
