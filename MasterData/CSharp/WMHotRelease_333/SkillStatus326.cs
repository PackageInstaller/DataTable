using UnityEngine;

public class SkillStatus326 : WarningFieldStatus100
{
	private int _firstLayer = 1;

	private int _specialLayer = 3;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(59, OnAfterDamage, this);
		_revertAnimCtrl = AnimCtrollerType.SFG_Attack;
		_warningAnimCtrl = AnimCtrollerType.Common_Warn;
		_attackTimelineName = "Skill_1b_erect";
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != Target.model.dynamicId || onAfterDamageEventParam.damageType != DamageType.Warning)
		{
			return;
		}
		PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
		if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			StatusData statusData = _statusInfo.AppendStatus.get_Item(0);
			if (onAfterDamageEventParam.target.model.ArmySpecify == ArmySpecify.Light)
			{
				statusData.Layer = _specialLayer;
			}
			else
			{
				statusData.Layer = _firstLayer;
			}
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, onAfterDamageEventParam.target, statusData);
		}
	}

	public override void OnWarningCheck(int id, IParam param)
	{
		if (Target.model.AttackDisabled)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("攻击被禁用了，不能触发警戒");
			}
			return;
		}
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		BaseUnitCtrl target = attackWarningCheckParam.Target;
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warningPos))
		{
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, null);
		}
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
}
