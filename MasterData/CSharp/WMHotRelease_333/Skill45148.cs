using System.Collections.Generic;

public class Skill45148 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _cardId = 10096;

	private Dictionary<int, int> _summonUnit = new Dictionary<int, int>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 8);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce || _summonUnit.Count >= 5)
		{
			return;
		}
		List<MapGridItemCtrl> skillGridTargets = SkillTargetsHelper.GetSkillGridTargets(_unit.model, _unit.model.pos, _skill.skBase);
		if (skillGridTargets.Count != 0)
		{
			int index = 0;
			if (skillGridTargets.Count > 1)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleTurnEvtParam.PerformData);
				index = probabilityTriggerData.GetRandomInt(0, skillGridTargets.Count);
			}
			RawOnlyPerformCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, "Passive_1", needInterceptPerform: false);
			RawSummonCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, skillGridTargets.get_Item(index).gridPos, _skill.ID, _cardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.CasterDynamicId == _unit.model.dynamicId && battleRoleEnterEvtParam.SkillId == _skill.ID && battleRoleEnterEvtParam.CardId == _cardId)
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleRoleEnterEvtParam.DynamicId;
			RawTriggerCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (_summonUnit.ContainsKey(battleUnitDeadEvtParam.victimDynamicId))
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleUnitDeadEvtParam.victimDynamicId;
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, battleData, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_summonUnit.Add(param.IntValue, 1);
		}
		else
		{
			_summonUnit.Remove(param.IntValue);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_summonUnit.Remove(param.IntValue);
		}
		else
		{
			_summonUnit.Add(param.IntValue, 1);
		}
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
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 8);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
