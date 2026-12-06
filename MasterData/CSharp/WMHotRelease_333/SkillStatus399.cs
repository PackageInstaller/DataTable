using System.Collections.Generic;

public class SkillStatus399 : BaseSkillStatus
{
	private ArmyType _targetArmyType;

	private int _changeShootRange;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetArmyType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_changeShootRange = int.Parse(_statusInfo.ParamArr[1]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (Target.model.ArmyTypes.Contains(_targetArmyType))
		{
			RawChangeAllShootRange(performData, Target, _changeShootRange);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (Target.model.ArmyTypes.Contains(_targetArmyType))
		{
			RawChangeAllShootRange(performData, Target, -_changeShootRange);
		}
	}

	private void RawChangeAllShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, -1);
		List<SkillInfo> activeSkill = unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
		SkillInfo commandSkill = unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.CanChangeRange)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, commandSkill.ID);
		}
	}
}
