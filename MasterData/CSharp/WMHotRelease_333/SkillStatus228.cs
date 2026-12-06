using UnityEngine;

public class SkillStatus228 : BaseSkillStatus
{
	private int _changeMoveValue;

	private float _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changeMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		_percent = float.Parse(_statusInfo.ParamArr[1]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.WeaponForce) * _percent);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Defense) * _percent);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, changeValue2);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _changeMoveValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.WeaponForce) * _percent);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Defense) * _percent);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, changeValue2);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _changeMoveValue);
	}
}
