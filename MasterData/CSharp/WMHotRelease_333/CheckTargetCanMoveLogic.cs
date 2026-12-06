public class CheckTargetCanMoveLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		if (target.model.isBlock || (int)target.model.MoveValue == 0)
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
