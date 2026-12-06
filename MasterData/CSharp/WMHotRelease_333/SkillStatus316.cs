using UnityEngine;

public class SkillStatus316 : BaseSkillStatus
{
	private int _addPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addPercent = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int num = Mathf.RoundToInt((float)(Target.model.GetOrigin(AttributeType.MaxHp) * _addPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxHp, num);
		RawPassiveRepairCommand.CreateAndExcute(performData, Target, Target, num, onlyArmor: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.RoundToInt((float)(Target.model.GetOrigin(AttributeType.MaxHp) * _addPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxHp, changeValue);
		if ((int)Target.model.Hp > (int)Target.model.MaxHp)
		{
			RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Hp, Target.model.MaxHp);
		}
	}
}
