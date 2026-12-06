public class SkillStatus486 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(49, OnBeforePerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 49);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 49);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId && (performCheckParam.Type == PerformProcessType.Attack || performCheckParam.Type == PerformProcessType.AttackBack) && (performCheckParam.Type != PerformProcessType.AttackBack || (performCheckParam.CheckParm is AttackCheckParam attackCheckParam && attackCheckParam.Attacker.model.dynamicId == Target.model.dynamicId)))
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
