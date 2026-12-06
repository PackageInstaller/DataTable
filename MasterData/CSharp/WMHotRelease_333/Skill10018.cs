using System.Collections.Generic;

public class Skill10018 : ActiveSkillCtrl, ITrigger
{
	private int _forcePercent;

	public override void Active()
	{
		base.Active();
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
	}

	public override void InActive()
	{
		base.InActive();
		BattleEventSystem.Inst.RemoveEventListener(67, OnStatusAdd, this);
	}

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(1));
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Attacker == null) && onStatusAddParam.Attacker.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == 20)
		{
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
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
		if (_unit.model.ActiveSkill.Count > 1)
		{
			int iD = _unit.model.ActiveSkill.get_Item(1).ID;
			SkillChargeCtrl skillChargeCtrl = _unit.skillCtrl.GetActiveSkill(iD).CDCtrl as SkillChargeCtrl;
			skillChargeCtrl.AddPower(1);
		}
	}
}
