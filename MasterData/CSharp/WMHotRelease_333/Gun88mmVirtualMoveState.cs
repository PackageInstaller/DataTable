public class Gun88mmVirtualMoveState : AIVirtualMoveState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		ISPGMode iSPGMode = _ai as ISPGMode;
		if (iSPGMode.GetSPGMode() != SelfPropelledArtilleryMode.Move)
		{
			iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.Move);
			_unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Move);
			_unit.view.PlayAnim(AnimState.reset);
			WMTimer.Delay(0.7f, () =>
			{
				base.Begin(param);
				_needFindTargetWhenMoveEnd = false;
			});
		}
		else
		{
			base.Begin(param);
			_needFindTargetWhenMoveEnd = false;
		}
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.VirtualMoveEnd)
		{
			if (_unit.model.pos == _unit.model.OriginPos)
			{
				ISPGMode iSPGMode = _ai as ISPGMode;
				iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.SetUp);
				_unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack);
				_unit.view.PlayAnim(AnimState.erect);
			}
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(_nextState, _nextStateParam);
			_ai.SetNextState(setAIStateParam);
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
