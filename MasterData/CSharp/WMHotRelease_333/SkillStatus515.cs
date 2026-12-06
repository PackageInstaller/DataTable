using System.Collections.Generic;

public class SkillStatus515 : BaseSkillStatus
{
	private int _addRange = 6;

	private int _currentCount = 1;

	private SkillCounter _currentExtraAction;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addRange = int.Parse(_statusInfo.ParamArr[0]);
		_currentCount = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		_currentExtraAction = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
		AddEventListener(performData, 4);
		RawChangeAllShootRange(performData, Target, _addRange);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 4);
		RawChangeAllShootRange(performData, Target, -_addRange);
	}

	public void OnBattleRound(int id, IParam param)
	{
		_currentExtraAction.SetTimes(0);
	}

	private void RawChangeAllShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, -1);
		List<SkillInfo> activeSkill = unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
		SkillInfo commandSkill = unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.CanChangeRange)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, commandSkill.ID);
		}
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_currentExtraAction.GetCounterTimes() < _currentCount && battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId && battleUnitDeadEvtParam.damageType != DamageType.AttackBackDamage)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = Target;
			if (battleUnitDeadEvtParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				_currentExtraAction.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, 1);
			}
		}
	}
}
