using System.Collections.Generic;
using UnityEngine;

public class SkillStatus456 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(59, OnAfterDamage, this);
		InitEventListenerInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
		AddEventListener(performData, 1);
		int origin = Target.model.GetOrigin(AttributeType.MaxArmor);
		float num = (float)(int)Target.model.Armor * 1f / (float)(int)Target.model.MaxArmor;
		int changeValue = Mathf.FloorToInt(num * (float)origin);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxArmor, origin);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, changeValue);
		Target.view.shieldCtrl.ChangeShieldEffect("VFX_BL003_Shield", "VFX_BL003_Shield_crack", "VFX_BL003_Shield_Repair");
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
		RemoveEventListener(performData, 1);
		int origin = Target.model.GetOrigin(AttributeType.MaxArmor);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxArmor, origin);
		if ((int)Target.model.Armor > (int)Target.model.MaxArmor)
		{
			RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, Target.model.MaxArmor);
		}
		Target.view.shieldCtrl.RevertShieldEffect();
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId != Target.model.dynamicId || (onAfterDamageEventParam.damageType != DamageType.AttackDamage && onAfterDamageEventParam.damageType != DamageType.SkillDamage && onAfterDamageEventParam.damageType != DamageType.TargetCombo))
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(Target, 3);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && !baseUnitCtrl.model.IsEnemyForce(Target.model))
			{
				RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, baseUnitCtrl, _statusInfo.AppendStatus.get_Item(0));
				RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, baseUnitCtrl, _statusInfo.AppendStatus.get_Item(1));
			}
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == Target.model.dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor && unitHpAndArmorChangeEvtParam.OldArmor > 0 && unitHpAndArmorChangeEvtParam.NewHp <= 0)
		{
			RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(2));
			RawRemoveBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, Target, null, StatusId);
		}
	}
}
