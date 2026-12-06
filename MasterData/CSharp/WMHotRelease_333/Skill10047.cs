using System.Collections.Generic;

public class Skill10047 : ActiveSkillCtrl
{
	private int _addMoveValue;

	private VirtualMoveComponent _virtualMoveComponent;

	private GridVector _unitOriginPosThisRound = GridVector.INVALID;

	private bool _isSetDisable;

	private SkillCounter _addMoveValueCounter;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_addMoveValue = int.Parse(skill.skBase.SkillParameter[0]);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			if (!_unit.model.OriginPos.IsInvalid)
			{
				if (_unitOriginPosThisRound.IsInvalid)
				{
					_unitOriginPosThisRound = _unit.model.OriginPos;
				}
				if (!_isSetDisable)
				{
					_isSetDisable = true;
					InActive();
					BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
				}
			}
		}, () =>
		{
			if (!(_unitOriginPosThisRound != _unit.model.pos))
			{
				_isSetDisable = false;
				Active();
				BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
			}
		});
		_addMoveValueCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
		_addMoveValueCounter.RawChangeCount(data, isSet: true, 1);
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId && _addMoveValueCounter.GetCounterTimes() != 0)
		{
			_addMoveValueCounter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
			if (_addMoveValueCounter.GetCounterTimes() <= 0)
			{
				RawRevertAttributeCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			}
		}
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		_unitOriginPosThisRound = GridVector.INVALID;
		if (_isSetDisable)
		{
			Active();
		}
		_isSetDisable = false;
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
		_isSetDisable = false;
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
	}
}
