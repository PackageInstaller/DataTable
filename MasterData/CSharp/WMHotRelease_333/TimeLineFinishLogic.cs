public class TimeLineFinishLogic : BaseSkillLogic
{
	private bool _needInterceptPerform = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic != null && data.SkillParamDic.ContainsKey("need_intercept_perform"))
		{
			_needInterceptPerform = data.SkillParamDic.get_Item("need_intercept_perform").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, _needInterceptPerform);
		return PerformData.NextPerform[0];
	}
}
