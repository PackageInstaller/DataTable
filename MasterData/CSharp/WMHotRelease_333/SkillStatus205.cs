public class SkillStatus205 : SkillStatus109
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(13, OnUnitBeforeShowWalkablePos, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 13);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 10, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 13);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 11, null, finishOnTrigger: false);
	}

	private void OnUnitBeforeShowWalkablePos(int id, IParam param)
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = param as BeforeUpdateWalkablePosParam;
		if (beforeUpdateWalkablePosParam.DynamicId == Target.model.dynamicId)
		{
			beforeUpdateWalkablePosParam.DisableMove = true;
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		base.PreExcuteTrigger(index, param);
		switch (index)
		{
		case 10:
			Target.model.DisableAttack();
			break;
		case 11:
			Target.model.EnableAttack();
			break;
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		base.RevertTrigger(index, param);
		switch (index)
		{
		case 10:
			Target.model.EnableAttack();
			break;
		case 11:
			Target.model.DisableAttack();
			break;
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		base.ExcuteTrigger(index, param);
	}

	public override void OnUndoDestroy(PerformData performData)
	{
		base.OnUndoDestroy(performData);
		Target.model.DisableAttack();
	}
}
