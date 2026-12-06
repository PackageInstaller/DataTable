using System.Collections.Generic;

public class SkillStatus170 : BaseSkillStatus
{
	private int _damageChangePercent;

	private int _changeShootRange = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _changeShootRange, -1);
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, Target, _changeShootRange, activeSkill.get_Item(i).ID);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_changeShootRange, -1);
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, Target, -_changeShootRange, activeSkill.get_Item(i).ID);
		}
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
		else if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit2 = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit2.DamageChangePercent -= _damageChangePercent;
		}
	}
}
