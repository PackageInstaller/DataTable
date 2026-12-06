public class Gun88mmTeleportState : AITeleportState
{
	protected Gun88mmAI _currentAI;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		_currentAI = _ai as Gun88mmAI;
		if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		}
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
			ChangeToSetUpMode();
			base.OnStateEvent(eventType, param);
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
			break;
		}
		case AIStateEventType.ClickSkillBtn:
			if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
			}
			else
			{
				base.OnStateEvent(eventType, param);
			}
			break;
		case AIStateEventType.ClickIdleBtn:
			ChangeToSetUpMode();
			base.OnStateEvent(eventType, param);
			break;
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
			return;
		}
		if (_movePerformData != null)
		{
			_movePerformData.Cancel();
		}
		if (_movePerformData != null)
		{
			_movePerformData.Clear();
		}
		if (UnitForcesManager.Inst.IsFriend(temp.model.unitForce, _unit.model.unitForce))
		{
			ChangeToSetUpMode();
			_unit.RevertPosAndFaceToOrigin();
			OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
			oneUnitEventParam.Unit = temp;
			OneUnitEventParam param = oneUnitEventParam;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param);
		}
		else if (temp.CanBeAttackedRightNow(clickPos))
		{
			if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
				return;
			}
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIReadyAttackState, temp);
			setAIStateParam.ReturnState = _currentState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
		else
		{
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			ChangeToSetUpMode();
			_unit.RevertPosAndFaceToOrigin();
			OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
			oneUnitEventParam.Unit = temp;
			OneUnitEventParam param2 = oneUnitEventParam;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param2);
		}
	}

	protected void ChangeToSetUpMode()
	{
		if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			_currentAI.SetSPGMode(SelfPropelledArtilleryMode.SetUp);
			_unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack);
			_unit.view.PlayAnim(AnimState.erect);
		}
	}
}
