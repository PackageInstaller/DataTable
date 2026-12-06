using UnityEngine;

public class SkillStatus516 : BaseSkillStatus
{
	private int _damageChangePercent = 10;

	private int _repairArmorPercent = 20;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercent = int.Parse(_statusInfo.ParamArr[0]);
		_repairArmorPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(133, OnCheckBloodDrain, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 133);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 133);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type == DamageType.AttackBackDamage)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _damageChangePercent * _layer;
			previewUnit.IgnoreDodge = true;
		}
	}

	private void OnCheckBloodDrain(int id, IParam param)
	{
		OnCheckBloodDrainParam onCheckBloodDrainParam = param as OnCheckBloodDrainParam;
		if (onCheckBloodDrainParam.Attacker.model.dynamicId == Target.model.dynamicId && onCheckBloodDrainParam.DamageType == DamageType.AttackBackDamage)
		{
			int value = Mathf.FloorToInt((float)(onCheckBloodDrainParam.DamageValue * _repairArmorPercent * _layer) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(onCheckBloodDrainParam.PerformData, Target, Target, value, onlyArmor: true);
		}
	}
}
