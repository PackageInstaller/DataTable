public class SkillStatus160 : BaseSkillStatus
{
	private int _attackRangeChange;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackRangeChange = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _attackRangeChange, -1);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_attackRangeChange, -1);
		RemoveEventListener(performData, 105);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId != Target.model.dynamicId)
		{
			return;
		}
		PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
		previewUnit.DamageChangePercent += int.Parse(_statusInfo.ParamArr[1]);
		if (damageChangeParam.SkillId != -1)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(damageChangeParam.SkillId);
			if (activeSkill != null && activeSkill.SkillInfo.skBase.SkillType == SkillType.Attack && activeSkill.SkillInfo.skBase.SkillRangeType == SkillRangeType.Field)
			{
				previewUnit.DamageChangePercent += int.Parse(_statusInfo.ParamArr[2]);
			}
		}
	}
}
