using UnityEngine;

public class SkillStatus175 : BaseSkillStatus
{
	private float _destroyChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_destroyChangePercent = float.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Destroy) * _destroyChangePercent * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.Destroy) * _destroyChangePercent * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Target.model.ArmySoldier == ArmySoldier.AirFighter)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			float num = (float)(Target.model.GetOrigin(AttributeType.WeaponForce) * int.Parse(_statusInfo.ParamArr[1])) * 0.01f;
			previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num;
		}
	}
}
