public class SkillStatus452 : BaseSkillStatus
{
	private int _buffId;

	private int _damageChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_buffId = int.Parse(_statusInfo.ParamArr[0]);
		_damageChangePercent = int.Parse(_statusInfo.ParamArr[1]);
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
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type != DamageType.RecoverHp && beforeDamageParam.Type != DamageType.RecoverArmor && beforeDamageParam.Type != DamageType.SkillRecover && beforeDamageParam.Type != DamageType.NormalRecover && beforeDamageParam.Target.BuffContainer.CheckHadBuff(_buffId))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
	}
}
