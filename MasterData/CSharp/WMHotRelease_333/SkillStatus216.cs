using UnityEngine;

public class SkillStatus216 : SkillStatus113
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 105);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId == CasterId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			int num = damageChangeParam.Target.model.MotorValue;
			int num2 = Mathf.RoundToInt(previewUnit.AttributeDic.get_Item(AttributeType.MotorValue));
			if (num < num2)
			{
				int num3 = Mathf.FloorToInt((num2 - num) / 5);
				num3 = ((num3 < 50) ? num3 : 50);
				previewUnit.DamageChangePercent += num3;
			}
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets.get_Item(0).model.dynamicId == Target.model.dynamicId)
			{
				return;
			}
		}
		ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
		extraMoveEventParam.StatusId = StatusId;
		extraMoveEventParam.Attacker = performCheckParam.ProcessAttacker;
		extraMoveEventParam.MoveValue = 3;
		performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
	}

	public override void HideBuffEffect()
	{
		base.HideBuffEffect();
		if ((object)Target != null)
		{
			Target.view.SetDefaultSkin();
		}
	}
}
