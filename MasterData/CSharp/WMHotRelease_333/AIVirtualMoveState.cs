public class AIVirtualMoveState : AIBaseState
{
	protected AIState _nextState = AIState.AITeleportState;

	protected AIState _returnState = AIState.None;

	protected object _nextStateParam;

	private GridVector _moveTargetPos;

	private BaseUnitCtrl _moveTargetUnit;

	protected bool _needFindTargetWhenMoveEnd = true;

	private GridVector _clickPos = GridVector.INVALID;

	public override void InitState(BaseAI rootState, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(rootState, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_needFindTargetWhenMoveEnd = param.needFindTargetWhenMoveEnd;
		_clickPos = param.clickPos;
		if (param.isGridVector)
		{
			_moveTargetPos = param.TargetStateParam as GridVector;
		}
		else
		{
			_moveTargetUnit = param.TargetStateParam as BaseUnitCtrl;
			GridVector clickPos = param.clickPos;
			if (clickPos != null)
			{
				_moveTargetPos = _unit.GetPosCanAttack(clickPos);
			}
			else
			{
				_moveTargetPos = _unit.GetPosCanAttack(_moveTargetUnit);
			}
		}
		_returnState = param.ReturnState;
		_unit.VirtualMove(_moveTargetPos);
		if (param.FollowingState != null && param.FollowingState.TargetState != AIState.None)
		{
			_nextState = param.FollowingState.TargetState;
			_nextStateParam = param.FollowingState.TargetStateParam;
		}
		else if (_returnState != AIState.None)
		{
			_nextState = _returnState;
		}
	}

	public override void End()
	{
		GameAudioManger.Inst.StopBattleMoveSoundEffect();
		UnitHelper.RefreshEnemiesDangerSign(_unit);
		if ((_unit.model.CanTurn && _unit.model.OriginPos != _unit.model.pos) || !_needFindTargetWhenMoveEnd)
		{
			_ai.CancelSearchAttackTargets();
		}
		else
		{
			_ai.FindVirtualTargets();
		}
		_nextState = AIState.AITeleportState;
		_nextStateParam = null;
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.VirtualMoveEnd)
		{
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(_nextState, _nextStateParam);
			setAIStateParam.ReturnState = _returnState;
			setAIStateParam.clickPos = _clickPos;
			_ai.SetNextState(setAIStateParam);
		}
	}
}
