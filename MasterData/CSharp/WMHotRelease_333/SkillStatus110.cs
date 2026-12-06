public class SkillStatus110 : BaseSkillStatus, ITrigger
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		AddEventListener(performData, 67);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	public void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && onStatusAddParam.StatusId == 2)
		{
			Target.BuffContainer.GetStatus(2)?.SetBuffState(BuffState.Pause);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.BuffContainer.GetStatus(2)?.SetBuffState(BuffState.Pause);
		}
		else
		{
			Target.BuffContainer.GetStatus(2)?.SetBuffState(BuffState.Enable);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.BuffContainer.GetStatus(2)?.SetBuffState(BuffState.Enable);
		}
		else
		{
			Target.BuffContainer.GetStatus(2)?.SetBuffState(BuffState.Pause);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
