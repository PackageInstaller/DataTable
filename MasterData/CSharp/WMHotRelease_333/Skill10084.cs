using System.Collections.Generic;

public class Skill10084 : ActiveSkillCtrl, ITrigger
{
	private int _skillID;

	private int _count;

	private int _statusId = 88;

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
	}

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillID = int.Parse(skill.skBase.SkillParameter[2]);
		_count = int.Parse(skill.skBase.SkillParameter[3]);
		if (skill.Lv == 4)
		{
			BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		}
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.SkillId == 10084)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDodge = true;
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (SkillInfo.Lv == 4)
		{
			BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status != null)
		{
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillID);
			SkillChargeCtrl skillChargeCtrl = activeSkill.CDCtrl as SkillChargeCtrl;
			skillChargeCtrl.AddPower(_count);
		}
	}
}
