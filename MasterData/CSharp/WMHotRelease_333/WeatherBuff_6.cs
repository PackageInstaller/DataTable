public class WeatherBuff_6 : BaseSkillStatus, ITrigger
{
	private const int MoveSubOfLand = 1;

	private const int MoveSubOfAir = 2;

	private const int AttackRangeSub = 1;

	private int _realSubMove;

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ReduceRange();
		}
		else
		{
			RevertRange();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			RevertRange();
		}
		else
		{
			ReduceRange();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	private void ReduceRange()
	{
		if (Target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			_realSubMove = SetUnitAttribute.ChangeAttribute(Target, AttributeType.MoveValue, -1, -1);
		}
		else
		{
			_realSubMove = SetUnitAttribute.ChangeAttribute(Target, AttributeType.MoveValue, -2, -1);
		}
		Target.model.AttackRangeChange(-1);
		Target.model.SignCannotRevertAttackRange(-1);
	}

	private void RevertRange()
	{
		SetUnitAttribute.RevertAttributeChange(Target, AttributeType.MoveValue, _realSubMove, -1);
		Target.model.AttackRangeChange(1);
		Target.model.SignCannotRevertAttackRange(1);
	}
}
