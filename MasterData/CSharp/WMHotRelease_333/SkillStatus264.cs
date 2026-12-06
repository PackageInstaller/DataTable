using UnityEngine;

public class SkillStatus264 : BaseSkillStatus
{
	private float _percent;

	private int _damagePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = float.Parse(_statusInfo.ParamArr[0]) * 0.01f;
		_damagePercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Type == DamageType.AttackBackDamage && damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit.DamageChangePercent -= _damagePercent;
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.MotorValue) * _percent);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.MotorValue) * _percent);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue);
		RemoveEventListener(performData, 105);
	}
}
