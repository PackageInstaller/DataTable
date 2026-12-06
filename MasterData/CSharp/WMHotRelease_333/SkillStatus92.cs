public class SkillStatus92 : BaseSkillStatus
{
	private int _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		RemoveEventListener(performData, 43);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit.DamageChangePercent -= _percent;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageAppendBuff.Add(_statusInfo.AppendStatus.get_Item(0));
		}
	}
}
