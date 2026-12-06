public class DecorationStaticSelectState : AIStaticSelectState
{
	private bool _needHideUI = true;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		BlockUnitCtrl unit = (BlockUnitCtrl)_unit;
		BattleUI.inst.SelectUnitUIAnim.ShowSelectBlockUnitUI(unit);
		BattleEventParam.BattleClickUnitEventParam.dynamicId = _unit.model.dynamicId;
		BattleEventParam.BattleClickUnitEventParam.cardId = _unit.model.cardId;
		BattleEventParam.BattleClickUnitEventParam.unitPos = _unit.model.pos;
		BattleEventSystem.Inst.DispatchEvent(75, BattleEventParam.BattleClickUnitEventParam);
	}

	public override void End()
	{
		if (_needHideUI)
		{
			BattleUI.inst.SelectUnitUIAnim.HideSelectBlockUnitUI();
		}
		_needHideUI = false;
		BattleEventParam.BattleClickUnitEventParam.dynamicId = _unit.model.dynamicId;
		BattleEventParam.BattleClickUnitEventParam.cardId = _unit.model.cardId;
		BattleEventParam.BattleClickUnitEventParam.unitPos = _unit.model.pos;
		BattleEventSystem.Inst.DispatchEvent(76, BattleEventParam.BattleClickUnitEventParam);
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.SelectOptionGrid:
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
			_needHideUI = true;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.CurrentUnitDeselect, null);
			break;
		case AIStateEventType.SelectUnit:
		{
			BaseUnitCtrl selectUnit = (param as SelectUnitEventParam).SelectUnit;
			if (selectUnit.model.dynamicId != _unit.model.dynamicId)
			{
				_needHideUI = selectUnit.model.ArmySoldier != ArmySoldier.BlockUnit;
				OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
				oneUnitEventParam.Unit = selectUnit;
				OneUnitEventParam param2 = oneUnitEventParam;
				GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param2);
			}
			break;
		}
		}
	}
}
