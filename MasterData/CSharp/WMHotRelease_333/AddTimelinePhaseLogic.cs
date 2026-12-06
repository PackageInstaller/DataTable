public class AddTimelinePhaseLogic : BaseSkillLogic
{
	private string[] _phaseArr;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_phaseArr = data.SkillParamDic.get_Item("phase").ToString().Split(',');
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		inputData.TimelinePhases.AddRange(_phaseArr);
		return PerformData.NextPerform[0];
	}
}
