public class ImmuneBuffLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		OnStatusAddParam onStatusAddParam = inputData.EventParam as OnStatusAddParam;
		onStatusAddParam.IsImmune = true;
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
