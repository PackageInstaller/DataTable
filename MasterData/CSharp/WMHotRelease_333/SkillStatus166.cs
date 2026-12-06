public class SkillStatus166 : BaseSkillStatus, ITrigger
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
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 52);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			processInterruptCheckParam.IsInterrupt = true;
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: true);
			Target.model.DisableAttack();
		}
		else
		{
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: false);
			Target.model.EnableAttack();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: false);
			Target.model.EnableAttack();
		}
		else
		{
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: true);
			Target.model.DisableAttack();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
