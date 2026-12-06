public class SkillStatus517 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(52, OnProcessInterruptCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 52);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 52);
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			processInterruptCheckParam.IsInterrupt = true;
		}
	}
}
