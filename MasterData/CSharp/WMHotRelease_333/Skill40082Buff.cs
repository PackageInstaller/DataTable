using UnityEngine;

public class Skill40082Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _weaponForcePercent;

	private int _armorPercent;

	private bool isAdded;

	private float _result;

	private int _forceChangeValue;

	private int _maxLayer;

	private int _nowLayer;

	private int _lastLayer;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_weaponForcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxLayer = int.Parse(_skill.skBase.SkillParameter[2]);
		_armorPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_forceChangeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _weaponForcePercent) * 0.01f);
		_nowLayer = 0;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId)
		{
			if (_unit.BuffContainer.CheckHadBuff(_statusId) && _nowLayer < _maxLayer)
			{
				RawChangeAttributeCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _forceChangeValue);
				_lastLayer = _nowLayer;
				_nowLayer++;
			}
			float num = (int)_unit.model.MaxArmor;
			int value = Mathf.FloorToInt(num * 0.01f * (float)_armorPercent);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		base.RevertTrigger(index, param);
		_nowLayer = _lastLayer;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
