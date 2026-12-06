using UnityEngine;

public class BuffExtraRemoveCondition5 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 50);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 50);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			baseUnitCtrl = attackCheckParam.Attacker;
		}
		SkillCheckParam skillCheckParam = null;
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			baseUnitCtrl = skillCheckParam.Attacker;
		}
		if (baseUnitCtrl == null)
		{
			return;
		}
		if (baseUnitCtrl.model.dynamicId == _targetDynamicId && performCheckParam.Type == PerformProcessType.Attack)
		{
			Debug.Log("主动普攻解除状态");
			RemoveBuff(performCheckParam.PerformData);
		}
		else if (baseUnitCtrl.model.dynamicId == _targetDynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillInfo skillInfo = baseUnitCtrl.skillCtrl.GetActiveSkill(skillCheckParam.SkillInfo.ID).SkillInfo;
			if (skillInfo.skBase.SkillType == SkillType.Attack)
			{
				Debug.Log("主动技能造成伤害解除状态");
				RemoveBuff(performCheckParam.PerformData);
			}
		}
	}
}
