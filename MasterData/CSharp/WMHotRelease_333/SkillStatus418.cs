public class SkillStatus418 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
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
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack || skillCheckParam.SkillInfo.skBase.SkillRangeType != SkillRangeType.Field)
		{
			return;
		}
		foreach (BaseUnitCtrl skillTarget in skillCheckParam.SkillTargets)
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, Target, skillTarget, _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
