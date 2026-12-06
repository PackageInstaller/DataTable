using System.Collections.Generic;
using UnityEngine;

public class Skill10091 : ActiveSkillCtrl, ITrigger
{
	private int _addForceValue = 50;

	private int _buffId = 208;

	private int _ammonBuffId = 207;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		int num = int.Parse(skill.skBase.SkillParameter[0]);
		int origin = _unit.model.GetOrigin(AttributeType.WeaponForce);
		_addForceValue = Mathf.FloorToInt((float)(origin * num) * 0.01f);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		InActive();
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.skillPerform, DamageType.None);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			if (onStatusAddParam.StatusId == _buffId)
			{
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForceValue);
			}
			if (onStatusAddParam.StatusId == _ammonBuffId && !onStatusAddParam.IsAddLayer)
			{
				RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			if (onStatusEndParam.StatusId == _buffId)
			{
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForceValue);
			}
			if (onStatusEndParam.StatusId == _ammonBuffId)
			{
				RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void ChangeActiveSkillState(bool isInActive)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(SkillInfo.ID);
		if (activeSkill != null)
		{
			if (isInActive)
			{
				activeSkill.InActive();
			}
			else
			{
				activeSkill.Active();
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: true);
		}
		else
		{
			ChangeActiveSkillState(isInActive: false);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: false);
		}
		else
		{
			ChangeActiveSkillState(isInActive: true);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.RemoveEventListener(68, OnStatusEnd, this);
	}
}
