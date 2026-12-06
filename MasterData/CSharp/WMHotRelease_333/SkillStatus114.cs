public class SkillStatus114 : BaseSkillStatus
{
	private int _damageChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercent = -int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.SkillDamage || beforeDamageParam.Type == DamageType.AttackBackDamage || beforeDamageParam.Type == DamageType.TransferDamage || beforeDamageParam.Type == DamageType.Splash || beforeDamageParam.Type == DamageType.Warning || beforeDamageParam.Type == DamageType.TargetCombo || beforeDamageParam.Type == DamageType.AddDamage))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _damageChangePercent * _layer;
		}
	}
}
