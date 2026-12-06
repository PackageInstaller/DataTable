using System.Collections.Generic;
using UnityEngine;

public class Skill10152 : ActiveSkillCtrl, ITrigger
{
	private int _subPercent = 50;

	private int _buffId = 475;

	private int _checkBuff1 = 474;

	private string _attackTimeLine = "Attack_1";

	private int _commondSkill = 20128;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_subPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_buffId = int.Parse(skill.skBase.SkillParameter[1]);
		_attackTimeLine = ((_buffId != _checkBuff1) ? "Attack_2" : "Attack_1");
		_commondSkill = ((_buffId != _checkBuff1) ? 20129 : 20128);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(68, OnStatusEnd, this);
		BattleEventSystem.Inst.AddEventListener(107, OnCheckReplaceTimeline, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		int num = Mathf.FloorToInt((float)((100 - _subPercent) * _unit.model.GetDynamic(AttributeType.Hp)) * 0.01f);
		if (num < 1)
		{
			num = 1;
		}
		RawSetAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.Hp, num);
		RefreshHpBarData.RawRefreshHpBar(data, _unit);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == _buffId)
		{
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusEndParam.StatusId == _buffId)
		{
			RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void OnCheckReplaceTimeline(int id, IParam param)
	{
		CheckReplaceTimelineParam checkReplaceTimelineParam = param as CheckReplaceTimelineParam;
		if (checkReplaceTimelineParam.Attacker.model.dynamicId == _unit.model.dynamicId && (checkReplaceTimelineParam.DamageType == DamageType.AttackDamage || checkReplaceTimelineParam.DamageType == DamageType.AttackBackDamage) && _unit.BuffContainer.CheckHadBuff(_buffId))
		{
			checkReplaceTimelineParam.NewTimelineName = checkReplaceTimelineParam.OldTimelineName + "b";
		}
	}

	private void ChangeActiveSkillState(bool isInActive)
	{
		_unit.skillCtrl.GetActiveSkill(SkillInfo.ID)?.CDCtrl.SetPause(!isInActive);
	}

	private void ChangeCommondSkillInActive(bool isInActive)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_commondSkill);
		if (activeSkill != null)
		{
			if (isInActive)
			{
				activeSkill.Active();
			}
			else
			{
				activeSkill.InActive();
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: true);
			ChangeCommondSkillInActive(isInActive: true);
		}
		else
		{
			ChangeActiveSkillState(isInActive: false);
			ChangeCommondSkillInActive(isInActive: false);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: false);
			ChangeCommondSkillInActive(isInActive: false);
		}
		else
		{
			ChangeActiveSkillState(isInActive: true);
			ChangeCommondSkillInActive(isInActive: true);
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
		BattleEventSystem.Inst.RemoveEventListener(107, OnCheckReplaceTimeline, this);
	}
}
