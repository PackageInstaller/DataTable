public class CheckProbabilityLogic : BaseSkillLogic
{
	private int _percent;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_percent = int.Parse(data.SkillParamDic.get_Item("percent").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		if (probabilityTriggerData.GetIsTriggerByProbability(_percent))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_percent = 0;
	}
}
