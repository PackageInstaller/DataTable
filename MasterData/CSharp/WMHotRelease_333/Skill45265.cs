using System.Collections.Generic;

public class Skill45265 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _statusId1 = 38;

	private bool _interruptRemove;

	private int _addRange = 1;

	private int _addPowerPercent = 20;

	private SkillFlag _flag;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addRange = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPowerPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_flag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(122, OnBeforeRemoveStatus, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 59);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 122);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 59);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 122);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, 1, GridRangeType.Sudoku);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && baseUnitCtrl.model.IsEnemyForce(_unit.model))
			{
				return;
			}
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId1 && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && !_flag.GetFlag())
		{
			ChangeShootRange(onStatusAddParam.PerformData, _addRange);
			SetUnitAttribute.ChangeAttribute(_unit, AttributeType.WeaponForce, _addPowerPercent, _unit.model.dynamicId);
			_flag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId1 && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && _flag.GetFlag())
		{
			ChangeShootRange(onStatusEndParam.PerformData, -_addRange);
			SetUnitAttribute.RevertAttributeChange(_unit, AttributeType.WeaponForce, _addPowerPercent, _unit.model.dynamicId);
			_flag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	private void ChangeShootRange(PerformData performData, int range)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, _unit, range, -1);
		List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, range, activeSkill.get_Item(i).ID);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_flag.RawSetFlag(performData, value: false);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_flag.RawSetFlag(performData, value: true);
	}

	private void OnBeforeRemoveStatus(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId1 && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && _interruptRemove)
		{
			_interruptRemove = false;
			onStatusEndParam.InterruptRemove = true;
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && onAfterDamageEventParam.damageType == DamageType.TargetCombo)
		{
			_interruptRemove = true;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_flag.Clear();
	}
}
