public class B4VirtualMoveState : AIVirtualMoveState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.view.PlayAnim(AnimState.deformed_on, () =>
		{
			base.Begin(param);
		});
		_needFindTargetWhenMoveEnd = false;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.VirtualMoveEnd)
		{
			_unit.view.PlayAnim(AnimState.deformed_off, () =>
			{
				AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(_nextState, _nextStateParam);
				_ai.SetNextState(setAIStateParam);
			});
		}
	}

	public override void End()
	{
		GameAudioManger.Inst.StopBattleMoveSoundEffect();
		_nextState = AIState.AITeleportState;
		_nextStateParam = null;
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
		_unit.RefreshSetCannotAttackSign();
		UnitHelper.RefreshEnemiesDangerSign(_unit);
		RunType = StateRunType.End;
	}
}
