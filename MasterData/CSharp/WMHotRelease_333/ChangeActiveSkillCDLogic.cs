public class ChangeActiveSkillCDLogic : BaseSkillLogic
{
	private bool _setSkillReady;

	private int _changeCount;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("set_skill_ready"))
		{
			_setSkillReady = data.SkillParamDic.get_Item("set_skill_ready").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("change_count"))
		{
			_changeCount = int.Parse(data.SkillParamDic.get_Item("change_count").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		ActiveSkillEnterCDCheckParam activeSkillEnterCDCheckParam = inputData.EventParam as ActiveSkillEnterCDCheckParam;
		if (_setSkillReady)
		{
			activeSkillEnterCDCheckParam.SetCD = 0;
		}
		else
		{
			activeSkillEnterCDCheckParam.ChangeCD = _changeCount;
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_changeCount = 0;
		_setSkillReady = false;
	}
}
