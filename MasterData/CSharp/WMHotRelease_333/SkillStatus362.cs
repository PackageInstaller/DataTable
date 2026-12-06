public class SkillStatus362 : BaseSkillStatus
{
	private int _percent = 20;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(95, OnCheckTriggerAttackBack, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 95);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 95);
		RemoveEventListener(performData, 43);
	}

	private void OnCheckTriggerAttackBack(int eventId, IParam param)
	{
		AttackBackCheckParam attackBackCheckParam = param as AttackBackCheckParam;
		if (attackBackCheckParam.Target.model.dynamicId == Target.model.dynamicId && WeaponSelectAndAttackHelper.WeaponSelect(Target, attackBackCheckParam.Attacker, DamageType.AttackBackDamage) != AttackWeaponType.None)
		{
			attackBackCheckParam.IsTrigger = true;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type == DamageType.AttackBackDamage)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _percent;
		}
	}
}
