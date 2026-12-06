public class SkillStatus435 : BaseSkillStatus
{
	private int _targetSkillId = 20122;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
	}

	public void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _targetSkillId)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(skillCheckParam.SkillGridTargets.get_Item(0).curUnit.dynamicId);
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, Target, unitCtrl, _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
