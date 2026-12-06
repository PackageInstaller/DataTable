public class SkillStatus475 : BaseSkillStatus
{
	private int _addMoveValue = 1;

	private int _currentCount = 1;

	private SkillCounter _currentExtraAction;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		_currentCount = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		_currentExtraAction = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
		AddEventListener(performData, 59);
		AddEventListener(performData, 4);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 59);
		RemoveEventListener(performData, 4);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
	}

	public void OnBattleRound(int id, IParam param)
	{
		_currentExtraAction.SetTimes(0);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
			{
				RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, onAfterDamageEventParam.target, _statusInfo.AppendStatus.get_Item(0));
			}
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

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void HideBuffEffect()
	{
		base.HideBuffEffect();
		if ((object)Target != null)
		{
			Target.view.SetDefaultSkin();
		}
	}
}
