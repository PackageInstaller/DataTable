using System.Collections.Generic;
using UnityEngine;

public class BuffExtraRemoveCondition6 : BuffExtraRemoveCondition
{
	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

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
		_targets.Clear();
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		_targets.Clear();
		BaseUnitCtrl baseUnitCtrl = null;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			_targets.Add(attackCheckParam.Target);
			baseUnitCtrl = attackCheckParam.Attacker;
		}
		SkillCheckParam skillCheckParam = null;
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets != null)
			{
				_targets.AddRange(skillCheckParam.SkillTargets);
			}
			baseUnitCtrl = skillCheckParam.Attacker;
		}
		if (baseUnitCtrl == null)
		{
			_targets.Clear();
		}
		else
		{
			if (_targets.Count <= 0)
			{
				return;
			}
			if (performCheckParam.Type == PerformProcessType.Skill)
			{
				SkillInfo skillInfo = baseUnitCtrl.skillCtrl.GetActiveSkill(skillCheckParam.SkillInfo.ID).SkillInfo;
				if (skillInfo.skBase.SkillType != SkillType.Attack)
				{
					_targets.Clear();
					return;
				}
			}
			bool flag = false;
			for (int i = 0; i < _targets.Count; i++)
			{
				if (_targetDynamicId == _targets.get_Item(i).model.dynamicId)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				CheckAttacker(baseUnitCtrl.model.dynamicId, performCheckParam.PerformData);
			}
			_targets.Clear();
		}
	}

	private void CheckAttacker(int attackerId, PerformData performData)
	{
		switch (_conditionParam)
		{
		case "0":
			Debug.Log("被任意单位攻击解除状态");
			RemoveBuff(performData);
			break;
		case "1":
			if (_buffCasterId == attackerId)
			{
				Debug.Log("被状态施放者攻击解除状态");
				RemoveBuff(performData);
			}
			break;
		}
	}
}
