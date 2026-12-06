using UnityEngine;

public class SkillStatus453 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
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
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type != DamageType.RecoverHp && beforeDamageParam.Type != DamageType.RecoverArmor && beforeDamageParam.Type != DamageType.SkillRecover && beforeDamageParam.Type != DamageType.NormalRecover)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.IsTraverse = false;
			if (beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Land))
			{
				int num = Mathf.RoundToInt((float)Target.model.GetOrigin(AttributeType.WeaponForce) * 0.15f);
				previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num;
			}
		}
	}
}
