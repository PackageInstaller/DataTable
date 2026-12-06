using UnityEngine;

public class Skill40132Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _addMove;

	private int _addForcePercent;

	private int _costArmorPercent;

	private SkillFlag _hasBuffFlag;

	private int _addForceValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_addMove = int.Parse(_skill.skBase.SkillParameter[1]);
		_addForcePercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_costArmorPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_addForceValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _addForcePercent) * 0.01f);
		_hasBuffFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasBuffFlag.SetFlag(flag: false);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if ((!(onStatusAddParam.Target != null) || onStatusAddParam.Target.model.dynamicId == _dynamicId) && onStatusAddParam.StatusId == _statusId && !_hasBuffFlag.GetFlag())
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _costArmorPercent) * 0.01f);
			if (num <= (int)_unit.model.Armor)
			{
				RawPassiveDamageCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, DamageType.SkillDamage, num);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForceValue);
				_hasBuffFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMove);
				RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if ((!(onStatusEndParam.Target != null) || onStatusEndParam.Target.model.dynamicId == _dynamicId) && onStatusEndParam.StatusId == _statusId && _hasBuffFlag.GetFlag())
		{
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForceValue);
			_hasBuffFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMove);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_hasBuffFlag.GetFlag())
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForceValue);
			_hasBuffFlag.RawSetFlag(performData, value: false);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMove);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_hasBuffFlag.Clear();
	}
}
