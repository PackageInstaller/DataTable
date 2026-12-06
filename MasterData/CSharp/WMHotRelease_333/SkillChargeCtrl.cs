using System.Collections.Generic;
using UnityEngine;

public class SkillChargeCtrl : BaseSkillCDCtrl
{
	private int _startPower;

	private int _attackTargetAdd = 1;

	private int _underAttackAdd = 1;

	private int _defeatTargetAdd = 1;

	private int _friendsDefeatedAdd = 2;

	private BaseUnitCtrl _self;

	private Dictionary<int, int> _targetInfo = new Dictionary<int, int>();

	private readonly List<int> _record = new List<int>();

	public int Power { get; protected set; }

	public int MaxPower { get; protected set; }

	public int UpperLimitPower { get; protected set; }

	public override void Init(int dynamicId, SkillInfo skill)
	{
		base.Init(dynamicId, skill);
		_self = UnitManager.Inst.GetUnitCtrl(dynamicId);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChargeSkillConfig.get_Item("0");
		MaxPower = int.Parse(readOnlyDictionary.get_Item("max_power"));
		_startPower = int.Parse(readOnlyDictionary.get_Item("start_power"));
		UpperLimitPower = MaxPower;
		_attackTargetAdd = int.Parse(readOnlyDictionary.get_Item("attack_target"));
		_underAttackAdd = int.Parse(readOnlyDictionary.get_Item("under_attack"));
		_defeatTargetAdd = int.Parse(readOnlyDictionary.get_Item("defeat_target"));
		_friendsDefeatedAdd = int.Parse(readOnlyDictionary.get_Item("friends_defeated"));
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(59, OnAfterDamage, this);
		BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (!unitCtrl.model.isBlock && !unitCtrl.model.IsSummoned)
		{
			if (battleUnitDeadEvtParam.casterDynamicId == _dynamicId)
			{
				AddPowerPerform(battleUnitDeadEvtParam.PerformData, _defeatTargetAdd);
			}
			else if (UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _self.model.unitForce))
			{
				AddPowerPerform(battleUnitDeadEvtParam.PerformData, _friendsDefeatedAdd);
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null)
		{
			return;
		}
		PreviewUnit previewAttacker = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
		if (DamageHelper.IsDodge(previewAttacker))
		{
			return;
		}
		if (onAfterDamageEventParam.attacker.model.dynamicId == _dynamicId)
		{
			if (onAfterDamageEventParam.target.model.isBlock || onAfterDamageEventParam.SkillId == _skill.ID)
			{
				return;
			}
			if (onAfterDamageEventParam.damageType == DamageType.TargetCombo || onAfterDamageEventParam.damageType == DamageType.Warning)
			{
				AddPowerPerform(onAfterDamageEventParam.PerformData, _attackTargetAdd);
				return;
			}
			int dynamicId = onAfterDamageEventParam.target.model.dynamicId;
			if (_targetInfo.ContainsKey(dynamicId))
			{
				_targetInfo.get_Item(dynamicId)++;
			}
			else
			{
				_targetInfo.Add(dynamicId, 1);
			}
		}
		else if (onAfterDamageEventParam.target.model.dynamicId == _dynamicId)
		{
			AddPowerPerform(onAfterDamageEventParam.PerformData, _underAttackAdd);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in _targetInfo)
		{
			if (item.Value > num)
			{
				num = item.Value;
			}
		}
		if (num > 0)
		{
			AddPowerPerform(battleUnitActEndAddBuff.PerformData, num * _attackTargetAdd);
		}
		_targetInfo.Clear();
	}

	private void AddPowerPerform(PerformData data, int power)
	{
		if (Power < MaxPower)
		{
			int addPower = power;
			if (Power + power > MaxPower)
			{
				addPower = MaxPower - Power;
			}
			ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
			battleData.Init(_self, _skill.ID, addPower);
			battleData.PreExcute();
			data.AppendPerform(battleData);
		}
	}

	public void SubPower(int value)
	{
		if (!_isPause)
		{
			Power -= value;
			Power = Mathf.Max(Power, 0);
		}
	}

	public void AddPower(int value)
	{
		if (!_isPause)
		{
			Power += value;
			Power = Mathf.Min(Power, MaxPower);
		}
	}

	public override void SetCD(int value)
	{
		if (!_isPause)
		{
			Power = value;
		}
	}

	public override int GetCD()
	{
		return Power;
	}

	public override void OnBattleStart()
	{
		Power = _startPower;
		if (_self == null)
		{
			_self = UnitManager.Inst.GetUnitCtrl(_dynamicId);
		}
	}

	public override void AfterSkillTrigger(int newCD = -1)
	{
		Power -= MaxPower;
		Power = Mathf.Max(Power, 0);
	}

	public override void SetSkillReady()
	{
		if (Power < MaxPower)
		{
			Power = MaxPower;
		}
	}

	public override void SetSkillReadyDebug()
	{
		SetSkillReady();
	}

	public override void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(59, OnAfterDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(85, OnAfterActedAddBuff, this);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int power = _record.Undo();
		Power = power;
	}

	public override void Record()
	{
		base.Record();
		_record.Record(Power);
	}
}
