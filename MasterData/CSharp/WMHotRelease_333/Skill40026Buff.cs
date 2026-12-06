using UnityEngine;

public class Skill40026Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _percent;

	private int _chargeSkillID;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_chargeSkillID = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(82, OnTriggerIntervene, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 82);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && onStatusAddParam.StatusId == _statusID)
		{
			int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(AttributeType.Defense) * 0.01f * (float)_percent);
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _dynamicId, _unit, AttributeType.Defense, changeValue);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId && onStatusEndParam.StatusId == _statusID)
		{
			int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(AttributeType.Defense) * 0.01f * (float)_percent);
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _dynamicId, _unit, AttributeType.Defense, changeValue);
		}
	}

	private void OnTriggerIntervene(int id, IParam param)
	{
		OnTriggerInterveneParam onTriggerInterveneParam = param as OnTriggerInterveneParam;
		if (onTriggerInterveneParam.Attacker.model.dynamicId == _dynamicId)
		{
			TriggerData battleData = BattleDataPool.Inst.GetBattleData<TriggerData>();
			battleData.Init(_unit, null, TriggerFrom.PassiveSkill, _skill.ID, 0, null);
			battleData.PreExcute();
			onTriggerInterveneParam.PerformData.AppendPerform(battleData);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		SkillChargeCtrl skillChargeCtrl = _unit.skillCtrl.GetActiveSkill(_chargeSkillID).CDCtrl as SkillChargeCtrl;
		skillChargeCtrl.AddPower(1);
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		SkillChargeCtrl skillChargeCtrl = _unit.skillCtrl.GetActiveSkill(_chargeSkillID).CDCtrl as SkillChargeCtrl;
		skillChargeCtrl.SubPower(1);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 82);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(AttributeType.Defense) * 0.01f * (float)_percent);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.Defense, changeValue);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(AttributeType.Defense) * 0.01f * (float)_percent);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.Defense, changeValue);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
