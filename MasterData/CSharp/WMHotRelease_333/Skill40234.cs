using UnityEngine;

public class Skill40234 : PassiveSkillCtrl
{
	private int _statusId = 85;

	private int _addRange = 1;

	private int _absorbDamagePercent = 50;

	private int _addForceAndDefPercent = 15;

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addRange = int.Parse(_skill.skBase.SkillParameter[0]);
		_absorbDamagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addForceAndDefPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(84, OnAfterCalculateDamage, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 84);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId)
		{
			SkillStatus85 skillStatus = _unit.BuffContainer.GetStatus(_statusId) as SkillStatus85;
			skillStatus.RawChangeRange(onStatusAddParam.PerformData, _addRange);
			_buffHalo.Excute(onStatusAddParam.PerformData);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId)
		{
			_buffHalo.Disable(onStatusEndParam.PerformData);
		}
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (!_unit.BuffContainer.CheckHadBuff(_statusId) || afterCalculateDamageParam.Target.model.dynamicId != _dynamicId || afterCalculateDamageParam.DamageType != DamageType.TransferDamage)
		{
			return;
		}
		int a = Mathf.FloorToInt((float)(afterCalculateDamageParam.DamageValue * _absorbDamagePercent) * 0.01f);
		int b = _unit.model.Armor;
		afterCalculateDamageParam.DamageValue -= Mathf.Min(a, b);
		foreach (StatusData buffDatum in _skill.skBase.BuffData)
		{
			RawAddBuffCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, _unit, _unit, buffDatum);
		}
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (target.model.IsEnemyForce(_unit.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return false;
		}
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			return false;
		}
		SkillStatus85 skillStatus = status as SkillStatus85;
		if (_unit.model.pos.ManhattanDistanceTo(targetPos) > skillStatus.GetRange())
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addForceAndDefPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _addForceAndDefPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue2);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addForceAndDefPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _addForceAndDefPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue2);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			_buffHalo.Disable(performData);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			_buffHalo.Excute(performData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 84);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_skillEventListener.Clear();
	}
}
