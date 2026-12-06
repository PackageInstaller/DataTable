public class SPG_ExtraActionTeleportState : AITeleportState
{
	private SelfPropelledArtilleryAI _currentAI;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		_currentAI = _ai as SelfPropelledArtilleryAI;
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		ISPGMode currentAI = _currentAI;
		if (currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		}
		else
		{
			ShowSelectUIOrAutoSelectTarget();
		}
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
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
				if (_unit.model.ActiveSkill.Count > 1)
				{
					SkillInfo skillInfo = (param as SelectSkillParam).skillInfo;
					if (skillInfo.skBase.SkillType != SkillType.Attack && skillInfo.skBase.ID == _unit.model.ActiveSkill.get_Item(1).ID)
					{
						base.OnStateEvent(eventType, param);
						break;
					}
				}
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
			}
			else
			{
				base.OnStateEvent(eventType, param);
			}
			break;
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	protected override void BeginProcess()
	{
	}

	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
		}
		else
		{
			if (!UnitForcesManager.Inst.IsEnemy(temp.model.unitForce, _unit.model.unitForce) || !temp.CanBeAttackedRightNow(clickPos))
			{
				return;
			}
			if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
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
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIExtraActionReadyAttackState, temp);
			setAIStateParam.ReturnState = _currentState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
	}
}
