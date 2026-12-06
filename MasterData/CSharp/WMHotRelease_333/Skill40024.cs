using System.Collections.Generic;
using UnityEngine;

public class Skill40024 : PassiveSkillCtrl
{
	private int _distance;

	private int _addPercent;

	private int _maxPercent;

	private int _needTargetFriendsCount;

	private int _repairPercent;

	private SkillCounter _nowPercentCounter;

	private BuffHalo _buffHalo;

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_needTargetFriendsCount = int.Parse(_skill.skBase.SkillParameter[3]);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[4]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_nowPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_nowPercentCounter.SetTimes(0);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land) || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance || target.model.isBlock)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (_nowPercentCounter.GetCounterTimes() < _maxPercent)
		{
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			_nowPercentCounter.RawChangeCount(performData, isSet: false, _addPercent);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_nowPercentCounter.GetCounterTimes() > 0 && GetCount() < _maxPercent / _addPercent)
		{
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			_nowPercentCounter.RawChangeCount(performData, isSet: false, -_addPercent);
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		int count = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos).Count;
		if (count >= _needTargetFriendsCount)
		{
			RepairCheck.GetRepairDataWithValue(battleUnitActEndAddBuff.PerformData, _unit, _unit, DamageType.RecoverArmor, Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairPercent) * 0.01f), needTimelineEvent: false);
			if (_unit.model.CommandSkill != null)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(battleUnitActEndAddBuff.PerformData, _unit, _unit.model.CommandSkill.ID);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
		SkillComponentManager.Inst.ClearComponent(_nowPercentCounter);
		_skillEventListener.Clear();
	}

	private int GetCount()
	{
		int num = 0;
		List<int> list = _searchComponent.OnSearch(_unit.model.pos);
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (!unitCtrl.model.IsDead && UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _unit.model.unitForce) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				num++;
			}
		}
		return num;
	}
}
