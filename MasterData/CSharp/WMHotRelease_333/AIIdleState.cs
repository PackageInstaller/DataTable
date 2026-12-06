public class AIIdleState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		if (GameCtrl.inst.isInFighting)
		{
			CheckAutoBattleChangeEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<CheckAutoBattleChangeEvtParam>();
			BattleEventSystem.Inst.DispatchEvent(136, eventParamData);
		}
		_ai.PlayIdleAnimation();
		if (!_ai.AlreadyActed && RoundManager.inst.CurCorpsTurn == _unit.model.unitForcesData && UnitForcesManager.Inst.IsPlayerFriend(_unit.model.unitForce) && _unit.model.isEntryBattle)
		{
			_unit.view.ShowNoActionSign();
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
		if (!_ai.AlreadyActed)
		{
			_unit.view.HideNoActionSign();
		}
	}
}
