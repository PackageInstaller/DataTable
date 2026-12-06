public class SkillStatus165 : BaseSkillStatus
{
	private int _changeMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changeMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(52, OnProcessInterruptCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _changeMoveValue);
		AddEventListener(performData, 52);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _changeMoveValue);
		RemoveEventListener(performData, 52);
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		Target.view.ShowSuppressionEff();
	}

	public override void HideBuffEffect()
	{
		Target.view.HideSuppressionEff();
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
