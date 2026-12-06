using UnityEngine;

public class SkillStatus477 : BaseSkillStatus
{
	private int _minDis = 2;

	private int _perDis = 1;

	private int _perDemagePercent;

	private int _maxDemagePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_minDis = int.Parse(_statusInfo.ParamArr[0]);
		_perDis = int.Parse(_statusInfo.ParamArr[1]);
		_perDemagePercent = int.Parse(_statusInfo.ParamArr[2]);
		_maxDemagePercent = int.Parse(_statusInfo.ParamArr[3]);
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
		if (beforeDamageParam.Target.model.dynamicId != Target.model.dynamicId || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.TransferDamage && beforeDamageParam.Type != DamageType.Splash && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null))
		{
			int num = Target.model.pos.ManhattanDistanceTo(unitCtrl.model.pos);
			if (num > _minDis)
			{
				int num2 = Mathf.Min(_maxDemagePercent, (num - _minDis) / _perDis * _perDemagePercent);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= num2;
			}
		}
	}
}
