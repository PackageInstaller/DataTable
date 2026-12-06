using UnityEngine;

public class SkillStatus168 : BaseSkillStatus
{
	private int _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			int changeValue = Mathf.FloorToInt(Target.model.GetOrigin(AttributeType.Defense) * _percent / 100);
			RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, changeValue);
			int changeValue2 = Mathf.FloorToInt(Target.model.GetOrigin(AttributeType.MotorValue) * _percent / 100);
			RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue2);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			int changeValue = Mathf.FloorToInt(Target.model.GetOrigin(AttributeType.Defense) * _percent / 100);
			RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, changeValue);
			int changeValue2 = Mathf.FloorToInt(Target.model.GetOrigin(AttributeType.MotorValue) * _percent / 100);
			RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue2);
		}
	}
}
