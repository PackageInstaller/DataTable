public class SkillStatus385 : BaseSkillStatus
{
	private int _targetStatusId;

	private int _damageChangePercentPerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_damageChangePercentPerLayer = int.Parse(_statusInfo.ParamArr[1]);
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
		if (beforeDamageParam.Type == DamageType.AttackBackDamage && beforeDamageParam.AttackerId == Target.model.dynamicId && Target.BuffContainer.GetStatus(_targetStatusId) != null)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _damageChangePercentPerLayer * _layer;
		}
	}
}
