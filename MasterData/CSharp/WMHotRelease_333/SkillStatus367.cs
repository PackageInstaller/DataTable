using System.Collections.Generic;

public class SkillStatus367 : BaseSkillStatus
{
	private int _attackRangeChangePerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackRangeChangePerLayer = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = _attackRangeChangePerLayer * _layer;
		RawChangeAllShootRange(performData, Target, changeValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = _attackRangeChangePerLayer * _layer * -1;
		RawChangeAllShootRange(performData, Target, changeValue);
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

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		int num = newLayer - oldLayer;
		int num2 = _attackRangeChangePerLayer * num;
		Target.model.AttackRangeChange(num2);
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ActiveSkillCtrl activeSkill2 = Target.skillCtrl.GetActiveSkill(activeSkill.get_Item(i).ID);
				activeSkill2.ChangeSkillRange(num2);
			}
		}
	}
}
