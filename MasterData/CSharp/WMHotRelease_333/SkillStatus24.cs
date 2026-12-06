public class SkillStatus24 : BaseSkillStatus
{
	private int _damageAddRatio;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageAddRatio = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 105);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDodge = true;
		}
	}

	public void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit.DamageChangePercent += _damageAddRatio;
		}
	}
}
