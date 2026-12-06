using UnityEngine;

public class Skill40069Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private DefenceArea _area;

	private AttributeType _attribute;

	private int _percent;

	private int _maxPercent;

	private int _changeValue;

	private SkillFlag _ignoreAreaLimit;

	private BuffHalo _buffHalo;

	private SkillCounter _curPercent;

	private SkillCounter _allPercent;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_area = (DefenceArea)int.Parse(_skill.skBase.SkillParameter[0]);
		_attribute = (AttributeType)int.Parse(_skill.skBase.SkillParameter[1]);
		_percent = int.Parse(_skill.skBase.SkillParameter[2]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attribute) * _percent) * 0.01f);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_curPercent = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_allPercent = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (_unit.model.IsEnemyForce(target.model))
		{
			return false;
		}
		if (target.model.DefenceArea != _area && !_ignoreAreaLimit.GetFlag())
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		_allPercent.RawChangeCount(performData, isSet: false, _percent);
		if (_curPercent.GetCounterTimes() < _maxPercent)
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attribute, _changeValue);
			_curPercent.RawChangeCount(performData, isSet: false, _percent);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_curPercent.GetCounterTimes() > 0)
		{
			_allPercent.RawChangeCount(performData, isSet: false, -_percent);
			if (_allPercent.GetCounterTimes() - _percent < _maxPercent)
			{
				RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attribute, _changeValue);
				_curPercent.RawChangeCount(performData, isSet: false, -_percent);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_ignoreAreaLimit.Clear();
		_curPercent.Clear();
		_allPercent.Clear();
		_buffHalo = null;
		_ignoreAreaLimit = null;
		_curPercent = null;
		_allPercent = null;
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
		_buffHalo.Disable(performData);
		_buffHalo.Excute(performData);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
		_buffHalo.Disable(performData);
		_buffHalo.Excute(performData);
	}
}
