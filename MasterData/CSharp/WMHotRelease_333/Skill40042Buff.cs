using System.Collections.Generic;

public class Skill40042Buff : PassiveSkillCtrl
{
	private int _targetCount;

	private int _skillChargeId;

	private int _chargeCount;

	private int _targetId;

	private int _distance;

	private int _addDamage;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillChargeId = int.Parse(_skill.skBase.SkillParameter[1]);
		_chargeCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_targetId = int.Parse(_skill.skBase.SkillParameter[3]);
		_distance = int.Parse(_skill.skBase.SkillParameter[4]);
		_addDamage = int.Parse(_skill.skBase.SkillParameter[5]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(49, OnBeforePerformCheck, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 49);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			BaseUnitCtrl baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, baseUnitCtrl.model.pos);
			if (skillTargets.Count + 1 >= _targetCount)
			{
				RawTriggerCommand.CreateAndExcute(performCheckParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnBeforePerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			BaseUnitCtrl baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, baseUnitCtrl.model.pos);
			if (skillTargets.Count + 1 >= _targetCount)
			{
				RawTriggerCommand.CreateAndExcute(performCheckParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId != _dynamicId)
		{
			return;
		}
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			if (dicUnit.Value.model.cardId == _targetId && _unit.model.pos.ManhattanDistanceTo(dicUnit.Value.model.pos) <= _distance)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += _addDamage;
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillChargeId);
		SkillChargeCtrl skillChargeCtrl = activeSkill.CDCtrl as SkillChargeCtrl;
		skillChargeCtrl.AddPower(_chargeCount);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 49);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
