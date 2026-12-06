public class SkillStatus261 : BaseSkillStatus
{
	private int _damageChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(57, OnBeforeSearchTarget, this);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 57);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 57);
		RemoveEventListener(performData, 105);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.IgnoreIntervene = true;
		}
	}

	public void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(damageChangeParam.Type))
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (!beforeSearchPararm.Attacker.IsEnemyForce(Target.model))
		{
			return;
		}
		if (beforeSearchPararm.SkillId == -1)
		{
			beforeSearchPararm.IgnoreTarget.Add(Target.model.dynamicId, 1);
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeSearchPararm.Attacker.dynamicId);
		ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(beforeSearchPararm.SkillId);
		if (activeSkill != null && activeSkill.SkillInfo.skBase.SkillRangeType == SkillRangeType.Single)
		{
			beforeSearchPararm.IgnoreTarget.Add(Target.model.dynamicId, 1);
		}
	}
}
