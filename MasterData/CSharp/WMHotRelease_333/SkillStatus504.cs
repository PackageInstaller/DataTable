public class SkillStatus504 : BaseSkillStatus
{
	private int _causeDamageSubPercent;

	private int _getDamageAddPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_causeDamageSubPercent = int.Parse(_statusInfo.ParamArr[0]);
		_getDamageAddPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 81);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if ((beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.TransferDamage && beforeDamageParam.Type != DamageType.Splash && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage) || (beforeDamageParam.Target.model.dynamicId != Target.model.dynamicId && beforeDamageParam.AttackerId != Target.model.dynamicId))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			if (!(unitCtrl == null) && !unitCtrl.BuffContainer.CheckHadBuff(StatusId))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += _getDamageAddPercent;
			}
		}
		else if (!beforeDamageParam.Target.BuffContainer.CheckHadBuff(StatusId))
		{
			PreviewUnit previewUnit2 = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit2.DamageChangePercent -= _causeDamageSubPercent;
		}
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && onStatusAddParam.StatusId == 506)
		{
			onStatusAddParam.IsImmune = true;
		}
	}
}
