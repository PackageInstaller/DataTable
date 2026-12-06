using UnityEngine;

public class SkillStatus386 : BaseSkillStatus
{
	private int _targetStatusId;

	private int _weaponForceChangePercentPerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_weaponForceChangePercentPerLayer = int.Parse(_statusInfo.ParamArr[1]);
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
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Land) && Target.BuffContainer.GetStatus(_targetStatusId) != null)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			int num = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.WeaponForce) * _weaponForceChangePercentPerLayer * _layer) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num;
		}
	}
}
