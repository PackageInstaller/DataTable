public class SkillStatus397 : BaseSkillStatus
{
	private ArmyType _targetArmyType;

	private int _addMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetArmyType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[1]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (Target.model.ArmyTypes.Contains(_targetArmyType))
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (Target.model.ArmyTypes.Contains(_targetArmyType))
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		}
	}
}
