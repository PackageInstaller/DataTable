using System.Collections.Generic;
using UnityEngine;

public class SkillStatus359 : BaseSkillStatus
{
	private int _range = 1;

	private int _percent = 20;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_range = int.Parse(_statusInfo.ParamArr[0]);
		_percent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != Target.model.dynamicId || !DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
		{
			return;
		}
		if (onAfterDamageEventParam.damageType == DamageType.SkillDamage)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(onAfterDamageEventParam.SkillId);
			if (activeSkill == null || activeSkill.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
		}
		PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			return;
		}
		BaseUnitCtrl target = onAfterDamageEventParam.target;
		if (!target.model.IsDead && (int)target.model.Hp > 0)
		{
			PassiveDamage(onAfterDamageEventParam.PerformData, target);
		}
		List<BaseUnitCtrl> splashTargets = FindTargetHelper.GetSplashTargets(Target, target, onAfterDamageEventParam.hitPos, _range, target.model.ArmyTypes.get_Item(0), GridRangeType.Sudoku);
		for (int i = 1; i < target.model.ArmyTypes.Count; i++)
		{
			List<BaseUnitCtrl> splashTargets2 = FindTargetHelper.GetSplashTargets(Target, target, onAfterDamageEventParam.hitPos, _range, target.model.ArmyTypes.get_Item(i), GridRangeType.Sudoku);
			for (int j = 0; j < splashTargets2.Count; j++)
			{
				if (!splashTargets.Contains(splashTargets2.get_Item(j)))
				{
					splashTargets.Add(splashTargets2.get_Item(j));
				}
			}
		}
		for (int k = 0; k < splashTargets.Count; k++)
		{
			PassiveDamage(onAfterDamageEventParam.PerformData, splashTargets.get_Item(k));
		}
	}

	private void PassiveDamage(PerformData performData, BaseUnitCtrl target)
	{
		int damageValue = Mathf.FloorToInt((float)(((int)target.model.MaxHp + (int)target.model.MaxArmor) * _percent) * 0.01f);
		RawPassiveDamageCommand.CreateAndExcute(performData, Target, target, DamageType.None, damageValue);
	}
}
