using UnityEngine;

public class SkillStatus177 : BaseSkillStatus
{
	private float _destroyChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_destroyChangePercent = float.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Destroy) * _destroyChangePercent * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Destroy) * _destroyChangePercent * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		RemoveEventListener(performData, 105);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId == Target.model.dynamicId && (int)damageChangeParam.Target.model.Armor <= 0)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit.DamageChangePercent += int.Parse(_statusInfo.ParamArr[1]);
		}
	}
}
