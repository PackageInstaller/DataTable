public class SkillStatus222 : BaseSkillStatus, ITrigger
{
	private int _addMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
		else
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
		else
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
