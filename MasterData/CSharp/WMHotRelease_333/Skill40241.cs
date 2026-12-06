using UnityEngine;

public class Skill40241 : PassiveSkillCtrl
{
	private int _addPercent;

	private int _repairPercentOfDmg = 30;

	private int _targetStatusId = 521;

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_repairPercentOfDmg = int.Parse(_skill.skBase.SkillParameter[1]);
		_targetStatusId = _skill.skBase.BuffData.get_Item(0).Id;
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(133, OnCheckBloodDrain, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 133);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (_unit.model.IsEnemyForce(target.model.unitForce))
		{
			return false;
		}
		if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			return CheckIsInRange(targetPos, 2);
		}
		return CheckIsInRange(targetPos, 1);
	}

	private bool CheckIsInRange(GridVector targetPos, int range)
	{
		int num = Mathf.Abs(targetPos.x - _unit.model.pos.x);
		int num2 = Mathf.Abs(targetPos.y - _unit.model.pos.y);
		return num <= range && num2 <= range;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MotorValue) * _addPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MotorValue, changeValue2);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MotorValue) * _addPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MotorValue, changeValue2);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId && SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos).Count != 0)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnCheckBloodDrain(int id, IParam param)
	{
		if (!_unit.BuffContainer.CheckHadBuff(_targetStatusId) || _unit.BuffContainer.GetStatus(_targetStatusId).GetLayer() < 2)
		{
			return;
		}
		OnCheckBloodDrainParam onCheckBloodDrainParam = param as OnCheckBloodDrainParam;
		int dynamicId = onCheckBloodDrainParam.Attacker.model.dynamicId;
		if ((dynamicId != _unit.model.dynamicId && !_buffHalo.GetUnitIsInHalo(dynamicId)) || !DamageHelper.CheckIsActiveDamage(onCheckBloodDrainParam.DamageType))
		{
			return;
		}
		if (onCheckBloodDrainParam.DamageType == DamageType.SkillDamage)
		{
			ActiveSkillCtrl activeSkill = onCheckBloodDrainParam.Attacker.skillCtrl.GetActiveSkill(onCheckBloodDrainParam.SkillId);
			if (activeSkill == null || activeSkill.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
		}
		int value = Mathf.FloorToInt((float)(onCheckBloodDrainParam.DamageValue * _repairPercentOfDmg) * 0.01f);
		RawPassiveRepairCommand.CreateAndExcute(onCheckBloodDrainParam.PerformData, _unit, onCheckBloodDrainParam.Attacker, value, onlyArmor: false);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && onStatusAddParam.StatusId == _targetStatusId)
		{
			RefreshHalo(onStatusAddParam.PerformData);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId && onStatusEndParam.StatusId == _targetStatusId)
		{
			RefreshHalo(onStatusEndParam.PerformData);
		}
	}

	private void RefreshHalo(PerformData performData)
	{
		_buffHalo.Disable(performData);
		_buffHalo.Excute(performData);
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

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 133);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_skillEventListener.Clear();
	}
}
