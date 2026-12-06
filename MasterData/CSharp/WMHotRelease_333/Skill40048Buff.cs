using System.Collections.Generic;

public class Skill40048Buff : PassiveSkillCtrl
{
	private Dictionary<int, bool> _dicHadBuff = new Dictionary<int, bool>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(82, InterveneEffect, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 82);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor && unitHpAndArmorChangeEvtParam.NewArmor <= 0)
		{
			RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void InterveneEffect(int eventId, IParam param)
	{
		OnTriggerInterveneParam onTriggerInterveneParam = param as OnTriggerInterveneParam;
		BaseUnitCtrl attacker = onTriggerInterveneParam.Attacker;
		BaseUnitCtrl target = onTriggerInterveneParam.Target;
		if (attacker.model.dynamicId == _unit.model.dynamicId)
		{
			int dynamicId = target.model.dynamicId;
			if (!_dicHadBuff.ContainsKey(dynamicId) || !_dicHadBuff.get_Item(dynamicId))
			{
				RawAddBuffCommand.CreateAndExcute(onTriggerInterveneParam.PerformData, _unit, target, _skill.skBase.BuffData.get_Item(1));
				TriggerData battleData = BattleDataPool.Inst.GetBattleData<TriggerData>();
				TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData2.IntValue = target.model.dynamicId;
				battleData.Init(_unit, null, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData2);
				battleData.PreExcute();
				onTriggerInterveneParam.PerformData.AppendPerform(battleData);
			}
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_dicHadBuff.Add(param.IntValue, value: true);
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_dicHadBuff.Remove(param.IntValue);
	}

	private void OnBattleRound(int id, IParam param)
	{
		_dicHadBuff.Clear();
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
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 82);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_dicHadBuff.Clear();
	}
}
