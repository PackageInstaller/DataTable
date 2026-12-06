using System.Collections.Generic;

public class Skill40108Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private DefenceArea _area;

	private int _addPercent;

	private AttributeType[] _attributes = new AttributeType[4]
	{
		AttributeType.WeaponForce,
		AttributeType.SecondWeaponForce,
		AttributeType.Defense,
		AttributeType.MotorValue
	};

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	private SkillCounter _charaters;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_area = (DefenceArea)int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(8, OnUnitEntry, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_charaters = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
		_skillEventListener.RawAddListener(performData, 8);
		CheckAddAttribute(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnUnitDead(int id, IParam param)
	{
		if (_charaters.GetCounterTimes() != 0)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (!unitCtrl.model.IsEnemyForce(_unit.model.unitForce) && (unitCtrl.model.DefenceArea == _area || _ignoreAreaLimit.GetFlag()))
			{
				int num = _charaters.GetCounterTimes() * _addPercent;
				_charaters.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, -1);
				SetUnitAttribute.RevertAllAttributeChange(battleUnitDeadEvtParam.PerformData, _unit, num, _unit.model.dynamicId, _attributes);
				int num2 = _charaters.GetCounterTimes() * _addPercent;
				SetUnitAttribute.ChangeAllAttribute(battleUnitDeadEvtParam.PerformData, _unit, num2, _unit.model.dynamicId, _attributes);
			}
		}
	}

	private void OnUnitEntry(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if (!unitCtrl.model.IsEnemyForce(_unit.model.unitForce) && (unitCtrl.model.DefenceArea == _area || _ignoreAreaLimit.GetFlag()))
		{
			if (_charaters.GetCounterTimes() > 0)
			{
				int num = _charaters.GetCounterTimes() * _addPercent;
				SetUnitAttribute.RevertAllAttributeChange(battleRoleEnterEvtParam.PerformData, _unit, num, _unit.model.dynamicId, _attributes);
			}
			_charaters.RawChangeCount(battleRoleEnterEvtParam.PerformData, isSet: false, 1);
			int num2 = _charaters.GetCounterTimes() * _addPercent;
			SetUnitAttribute.ChangeAllAttribute(battleRoleEnterEvtParam.PerformData, _unit, num2, _unit.model.dynamicId, _attributes);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		ClearAddAttribute(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		CheckAddAttribute(performData);
	}

	private void CheckAddAttribute(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(_unit.model.unitForcesData);
		int num = 0;
		for (int i = 0; i < allAliveUnitInCorps.Count; i++)
		{
			if (allAliveUnitInCorps.get_Item(i).model.DefenceArea == _area || _ignoreAreaLimit.GetFlag())
			{
				num++;
			}
		}
		if (num > 0)
		{
			int num2 = num * _addPercent;
			SetUnitAttribute.ChangeAllAttribute(performData, _unit, num2, _unit.model.dynamicId, _attributes);
			_charaters.RawChangeCount(performData, isSet: true, num);
		}
	}

	private void ClearAddAttribute(PerformData performData)
	{
		if (_charaters.GetCounterTimes() > 0)
		{
			int num = _charaters.GetCounterTimes() * _addPercent;
			SetUnitAttribute.RevertAllAttributeChange(performData, _unit, num, _unit.model.dynamicId, _attributes);
			_charaters.RawChangeCount(performData, isSet: true, 0);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 8);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
		_charaters.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
		ClearAddAttribute(performData);
		CheckAddAttribute(performData);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
		ClearAddAttribute(performData);
		CheckAddAttribute(performData);
	}
}
