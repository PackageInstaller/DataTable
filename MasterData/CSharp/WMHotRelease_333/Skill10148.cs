using System.Collections.Generic;

public class Skill10148 : ActiveSkillCtrl, ITrigger
{
	private int _ignoreDefensePercent = 80;

	private int _aroundDis = 1;

	private int _damagePercent = 200;

	private int _statusId = 470;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(68, OnStatusEnd, this);
		_ignoreDefensePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_aroundDis = int.Parse(skill.skBase.SkillParameter[1]);
		_damagePercent = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.Add(baseUnitCtrl);
		List<BaseUnitCtrl> list2 = list;
		SkillSearchUnitAroundPos skillSearchUnitAroundPos = new SkillSearchUnitAroundPos(_aroundDis, isManhattan: true);
		List<int> list3 = skillSearchUnitAroundPos.OnSearch(baseUnitCtrl.model.pos);
		foreach (int item in list3)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(_unit.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				list2.Add(unitCtrl);
			}
		}
		foreach (BaseUnitCtrl item2 in list2)
		{
			data.TryAddPreviewUnit(item2);
		}
		DamageCheck.GetSkillFieldDamageData(data, _unit, list2, _damagePercent, 0, SkillInfo.ID);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		RawReduceBuffLayerCommand.CreateAndExcute(data, _unit, _statusId, 1);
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

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.SkillId == SkillInfo.ID && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDefensePercent += _ignoreDefensePercent;
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == _statusId && !onStatusAddParam.IsAddLayer)
		{
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusEndParam.StatusId == _statusId)
		{
			RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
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
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.RemoveEventListener(68, OnStatusEnd, this);
	}
}
