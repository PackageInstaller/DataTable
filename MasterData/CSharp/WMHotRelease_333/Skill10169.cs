using System.Collections.Generic;

public class Skill10169 : ActiveSkillCtrl, ITrigger
{
	private int _summonCardId = 2123;

	private int _maxExistCount = 1;

	private List<int> _summonedDynamicIdList = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_summonCardId = int.Parse(skill.skBase.SkillParameter[0]);
		_maxExistCount = int.Parse(skill.skBase.SkillParameter[1]);
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.None);
		if (_summonedDynamicIdList.Count == _maxExistCount)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_summonedDynamicIdList.get_Item(0));
			RawSetAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, unitCtrl, AttributeType.Hp, 0);
			RawUnitDeadCommand.CreateAndExcute(data, unitCtrl, _unit.model.dynamicId, DamageType.SkillDamage, forceDead: true, SkillInfo.ID);
		}
		int elite = _unit.model.Info.Elite;
		int level = _unit.model.Info.level;
		MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
		RawSummonCommand.CreateAndExcute(data, _unit, mapGridItemCtrl.gridPos, SkillInfo.ID, _summonCardId, isMonster: false, elite, level, 1, null, "damage");
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.CasterDynamicId == _unit.model.dynamicId)
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleRoleEnterEvtParam.DynamicId;
			RawTriggerCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_summonedDynamicIdList.Contains(battleUnitDeadEvtParam.victimDynamicId))
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleUnitDeadEvtParam.victimDynamicId;
			battleData.IntList.Add(_summonedDynamicIdList.IndexOf(battleUnitDeadEvtParam.victimDynamicId));
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, battleData, finishOnTrigger: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			_summonedDynamicIdList.Add(param.IntValue);
			break;
		case 1:
			_summonedDynamicIdList.Remove(param.IntValue);
			break;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			_summonedDynamicIdList.Remove(param.IntValue);
			break;
		case 1:
			_summonedDynamicIdList.Insert(param.IntList.get_Item(0), param.IntValue);
			break;
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
