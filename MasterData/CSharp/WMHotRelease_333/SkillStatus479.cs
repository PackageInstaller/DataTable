public class SkillStatus479 : BaseSkillStatus
{
	private int _reduceMoveValue = -1;

	private int _subMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_reduceMoveValue = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_subMoveValue = _reduceMoveValue;
		if (_subMoveValue > (int)Target.model.MoveValue)
		{
			_subMoveValue = Target.model.MoveValue;
		}
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _subMoveValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _subMoveValue);
	}
}
