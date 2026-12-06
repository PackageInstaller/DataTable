public class AIStaticSelectState : AIBaseState
{
	private bool _needHideUI;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		if (Define.CardIdIsSelf(_unit.model.cardId))
		{
			BattleUI.inst.SelectUnitUIAnim.ShowStaticSelectSelfUnitUI(_unit);
		}
		else
		{
			BattleUI.inst.SelectUnitUIAnim.ShowSelectEnemyUnitUI(_unit);
		}
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = new BattleStaticSelectUnitEvtParam();
		battleStaticSelectUnitEvtParam.DynamicId = _unit.model.dynamicId;
		battleStaticSelectUnitEvtParam.IsStart = true;
		BattleEventSystem.Inst.DispatchEvent(16, battleStaticSelectUnitEvtParam);
	}

	public override void End()
	{
		if (_needHideUI)
		{
			if (Define.CardIdIsSelf(_unit.model.cardId))
			{
				BattleUI.inst.SelectUnitUIAnim.HideStaticSelectSelfUnitUI();
			}
			else
			{
				BattleUI.inst.SelectUnitUIAnim.HideSelectEnemyUnitUI();
			}
		}
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = new BattleStaticSelectUnitEvtParam();
		battleStaticSelectUnitEvtParam.DynamicId = _unit.model.dynamicId;
		battleStaticSelectUnitEvtParam.IsStart = false;
		BattleEventSystem.Inst.DispatchEvent(16, battleStaticSelectUnitEvtParam);
		UnitManager.Inst.SetAllUnitsHpBarState(show: true);
		_unit.view.RevertColor();
		_needHideUI = false;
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
				_needHideUI = !UnitForcesManager.Inst.IsFriend(_unit.model.unitForce, selectUnit.model.unitForce);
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
