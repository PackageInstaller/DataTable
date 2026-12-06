using System.Collections.Generic;

public class RecordUnitActionInRoundLogic : BaseSkillLogic
{
	private Dictionary<PerformProcessType, int> _actionRecord = new Dictionary<PerformProcessType, int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BattleEventSystem.Inst.AddEventListener(59, OnAfterDamage, this);
		BattleEventSystem.Inst.AddEventListener(3, OnUnitReachGrid, this);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
		return PerformData.NextPerform[0];
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && (onAfterDamageEventParam.damageType == DamageType.AttackDamage || onAfterDamageEventParam.damageType == DamageType.SkillDamage || onAfterDamageEventParam.damageType == DamageType.TargetCombo))
		{
			RecordUnitActionData battleData = BattleDataPool.Inst.GetBattleData<RecordUnitActionData>();
			battleData.Init(_unit, PerformData.SkillId, PerformData.Id, "0", PerformProcessType.Attack);
			battleData.PreExcute();
			onAfterDamageEventParam.PerformData.AppendPerform(battleData);
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _unit.model.dynamicId && battleReachGridEvtParam.PerformData != null)
		{
			RecordUnitActionData battleData = BattleDataPool.Inst.GetBattleData<RecordUnitActionData>();
			battleData.Init(_unit, PerformData.SkillId, PerformData.Id, "0", PerformProcessType.Move);
			battleData.PreExcute();
			battleReachGridEvtParam.PerformData.AppendPerform(battleData);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_actionRecord.Clear();
	}

	public void AddAction(PerformProcessType type)
	{
		if (!_actionRecord.ContainsKey(type))
		{
			_actionRecord.Add(type, 1);
		}
		else
		{
			_actionRecord.get_Item(type)++;
		}
	}

	public void RemoveAction(PerformProcessType type)
	{
		if (_actionRecord.ContainsKey(type))
		{
			_actionRecord.get_Item(type)--;
			if (_actionRecord.get_Item(type) <= 0)
			{
				_actionRecord.Remove(type);
			}
		}
	}

	public bool CheckHadAction(PerformProcessType type)
	{
		return _actionRecord.ContainsKey(type);
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(59, OnAfterDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(3, OnUnitReachGrid, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
		_actionRecord.Clear();
	}
}
